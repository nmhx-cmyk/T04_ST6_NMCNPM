using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using demo_nmcnpm.Models;

namespace demo_nmcnpm.Repositories
{
    public class SalesRepository
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["AnPhatDB_Final"].ConnectionString;

        public List<SaleProductItemViewModel> GetAvailableItems()
        {
            var result = new List<SaleProductItemViewModel>();
            const string sql = @"
                SELECT pi.product_item_id, p.product_id, p.product_name,
                       p.category, pi.serial_number, p.price
                FROM tblProductItem pi
                JOIN tblProduct p ON p.product_id = pi.product_id
                WHERE pi.status = 'InStock'
                ORDER BY p.category, p.product_name, pi.serial_number";

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new SaleProductItemViewModel
                        {
                            ProductItemId = (int)reader["product_item_id"],
                            ProductId = (int)reader["product_id"],
                            ProductName = reader["product_name"].ToString(),
                            Category = reader["category"].ToString(),
                            SerialNumber = reader["serial_number"].ToString(),
                            UnitPrice = (decimal)reader["price"]
                        });
                    }
                }
            }
            return result;
        }

        public int CreateInvoice(CreateInvoiceViewModel model, int userId)
        {
            var itemIds = (model.ProductItemIds ?? new List<int>()).Distinct().ToList();
            if (itemIds.Count == 0)
                throw new InvalidOperationException("Vui lòng chọn ít nhất một linh kiện.");

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        EnsureCustomer(con, tx, model);
                        var items = LoadAndLockItems(con, tx, itemIds);
                        if (items.Count != itemIds.Count)
                            throw new InvalidOperationException("Một hoặc nhiều serial đã hết hàng. Vui lòng tải lại danh sách.");

                        decimal total = items.Sum(x => x.UnitPrice);
                        if (model.DiscountAmount > total)
                            throw new InvalidOperationException("Giảm giá không được lớn hơn tổng tiền.");

                        int invoiceId = InsertInvoice(con, tx, model, userId, total);
                        foreach (var group in items.GroupBy(x => new { x.ProductId, x.UnitPrice }))
                            InsertDetail(con, tx, invoiceId, group.Key.ProductId, group.Count(), group.Key.UnitPrice);

                        foreach (var item in items)
                            LinkAndMarkSold(con, tx, invoiceId, item.ProductItemId);

                        tx.Commit();
                        return invoiceId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public InvoicePrintViewModel GetInvoice(int invoiceId)
        {
            InvoicePrintViewModel result = null;
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                const string headerSql = @"
                    SELECT i.invoice_id, i.created_at, i.customer_phone, c.full_name,
                           c.address, u.full_name AS seller_name, i.total_amount, i.discount_amount
                    FROM tblInvoice i
                    JOIN tblCustomer c ON c.phone = i.customer_phone
                    JOIN tblUser u ON u.user_id = i.user_id
                    WHERE i.invoice_id = @invoiceId";
                using (var cmd = new SqlCommand(headerSql, con))
                {
                    cmd.Parameters.Add("@invoiceId", SqlDbType.Int).Value = invoiceId;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        result = new InvoicePrintViewModel
                        {
                            InvoiceId = invoiceId,
                            CreatedAt = (DateTime)reader["created_at"],
                            CustomerPhone = reader["customer_phone"].ToString(),
                            CustomerName = reader["full_name"].ToString(),
                            CustomerAddress = reader["address"] == DBNull.Value ? "" : reader["address"].ToString(),
                            SellerName = reader["seller_name"].ToString(),
                            TotalAmount = (decimal)reader["total_amount"],
                            DiscountAmount = (decimal)reader["discount_amount"]
                        };
                    }
                }

                const string lineSql = @"
                    SELECT p.product_name, p.category, pi.serial_number, p.price
                    FROM tblInvoiceProductItem link
                    JOIN tblProductItem pi ON pi.product_item_id = link.product_item_id
                    JOIN tblProduct p ON p.product_id = pi.product_id
                    WHERE link.invoice_id = @invoiceId
                    ORDER BY p.category, p.product_name, pi.serial_number";
                using (var cmd = new SqlCommand(lineSql, con))
                {
                    cmd.Parameters.Add("@invoiceId", SqlDbType.Int).Value = invoiceId;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Lines.Add(new InvoicePrintLineViewModel
                            {
                                ProductName = reader["product_name"].ToString(),
                                Category = reader["category"].ToString(),
                                SerialNumber = reader["serial_number"].ToString(),
                                UnitPrice = (decimal)reader["price"]
                            });
                        }
                    }
                }
            }
            return result;
        }

        private static void EnsureCustomer(SqlConnection con, SqlTransaction tx, CreateInvoiceViewModel model)
        {
            const string sql = @"
                IF EXISTS (SELECT 1 FROM tblCustomer WHERE phone = @phone)
                    UPDATE tblCustomer SET full_name = @name, address = @address WHERE phone = @phone
                ELSE
                    INSERT INTO tblCustomer(phone, full_name, address) VALUES(@phone, @name, @address)";
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = model.CustomerPhone.Trim();
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = model.CustomerName.Trim();
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 255).Value = (object)model.CustomerAddress ?? DBNull.Value;
                cmd.ExecuteNonQuery();
            }
        }

        private static List<SaleProductItemViewModel> LoadAndLockItems(SqlConnection con, SqlTransaction tx, List<int> ids)
        {
            var parameterNames = ids.Select((x, i) => "@id" + i).ToArray();
            string sql = @"
                SELECT pi.product_item_id, pi.product_id, p.price
                FROM tblProductItem pi WITH (UPDLOCK, HOLDLOCK)
                JOIN tblProduct p ON p.product_id = pi.product_id
                WHERE pi.status = 'InStock' AND pi.product_item_id IN (" + string.Join(",", parameterNames) + ")";
            var result = new List<SaleProductItemViewModel>();
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                for (int i = 0; i < ids.Count; i++)
                    cmd.Parameters.Add(parameterNames[i], SqlDbType.Int).Value = ids[i];
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new SaleProductItemViewModel
                        {
                            ProductItemId = (int)reader["product_item_id"],
                            ProductId = (int)reader["product_id"],
                            UnitPrice = (decimal)reader["price"]
                        });
                    }
                }
            }
            return result;
        }

        private static int InsertInvoice(SqlConnection con, SqlTransaction tx, CreateInvoiceViewModel model, int userId, decimal total)
        {
            const string sql = @"
                INSERT INTO tblInvoice(customer_phone, user_id, total_amount, discount_amount, created_at)
                OUTPUT INSERTED.invoice_id
                VALUES(@phone, @userId, @total, @discount, GETDATE())";
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = model.CustomerPhone.Trim();
                cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                cmd.Parameters["@total"].Precision = 18; cmd.Parameters["@total"].Scale = 2;
                cmd.Parameters.Add("@discount", SqlDbType.Decimal).Value = model.DiscountAmount;
                cmd.Parameters["@discount"].Precision = 18; cmd.Parameters["@discount"].Scale = 2;
                return (int)cmd.ExecuteScalar();
            }
        }

        private static void InsertDetail(SqlConnection con, SqlTransaction tx, int invoiceId, int productId, int quantity, decimal price)
        {
            const string sql = "INSERT INTO tblInvoiceDetail(invoice_id, product_id, quantity, unit_price) VALUES(@invoiceId, @productId, @quantity, @price)";
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.Add("@invoiceId", SqlDbType.Int).Value = invoiceId;
                cmd.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = price;
                cmd.Parameters["@price"].Precision = 18; cmd.Parameters["@price"].Scale = 2;
                cmd.ExecuteNonQuery();
            }
        }

        private static void LinkAndMarkSold(SqlConnection con, SqlTransaction tx, int invoiceId, int productItemId)
        {
            const string sql = @"
                INSERT INTO tblInvoiceProductItem(invoice_id, product_item_id) VALUES(@invoiceId, @itemId);
                UPDATE tblProductItem SET status = 'Sold' WHERE product_item_id = @itemId AND status = 'InStock';
                IF @@ROWCOUNT <> 1 THROW 50001, N'Serial không còn trong kho.', 1;";
            using (var cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.Add("@invoiceId", SqlDbType.Int).Value = invoiceId;
                cmd.Parameters.Add("@itemId", SqlDbType.Int).Value = productItemId;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
