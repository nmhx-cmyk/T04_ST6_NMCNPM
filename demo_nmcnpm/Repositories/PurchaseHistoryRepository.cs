using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using demo_nmcnpm.Models;

namespace demo_nmcnpm.Repositories
{
    public class PurchaseHistoryRepository
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["AnPhatDB_Final"].ConnectionString;

        public PurchaseHistoryViewModel GetByPhone(string phone)
        {
            var result = new PurchaseHistoryViewModel
            {
                CustomerPhone = phone,
                IsFound = false
            };

            using (var con = new SqlConnection(_conn))
            {
                con.Open();

                // Get customer info
                const string customerSql = "SELECT full_name FROM tblCustomer WHERE phone = @phone";
                using (var cmd = new SqlCommand(customerSql, con))
                {
                    cmd.Parameters.AddWithValue("@phone", phone);
                    var name = cmd.ExecuteScalar();
                    if (name == null)
                        return result;
                    result.CustomerName = name.ToString();
                }

                // Get invoices with details
                const string invoiceSql = @"
                    SELECT i.invoice_id, i.created_at, i.total_amount, i.discount_amount
                    FROM tblInvoice i
                    WHERE i.customer_phone = @phone
                    ORDER BY i.created_at DESC";

                var invoiceList = new List<PurchaseHistoryItemViewModel>();
                var invoices = new Dictionary<int, PurchaseHistoryItemViewModel>();

                using (var cmd = new SqlCommand(invoiceSql, con))
                {
                    cmd.Parameters.AddWithValue("@phone", phone);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var inv = new PurchaseHistoryItemViewModel
                            {
                                InvoiceId = (int)reader["invoice_id"],
                                CreatedAt = (DateTime)reader["created_at"],
                                TotalAmount = (decimal)reader["total_amount"],
                                DiscountAmount = (decimal)reader["discount_amount"]
                            };
                            invoiceList.Add(inv);
                            invoices[inv.InvoiceId] = inv;
                        }
                    }
                }

                if (invoices.Count == 0)
                    return result;

                // Get details for all invoices
                const string detailSql = @"
                    SELECT link.invoice_id, p.product_name, p.category,
                           pi.serial_number, 1 AS quantity, d.unit_price
                    FROM tblInvoiceProductItem link
                    JOIN tblProductItem pi ON pi.product_item_id = link.product_item_id
                    JOIN tblProduct p ON p.product_id = pi.product_id
                    JOIN tblInvoiceDetail d ON d.invoice_id = link.invoice_id
                                           AND d.product_id = pi.product_id
                    WHERE link.invoice_id IN (
                        SELECT invoice_id FROM tblInvoice WHERE customer_phone = @phone
                    )
                    ORDER BY link.invoice_id DESC, p.product_name, pi.serial_number";

                using (var cmd = new SqlCommand(detailSql, con))
                {
                    cmd.Parameters.AddWithValue("@phone", phone);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int invoiceId = (int)reader["invoice_id"];
                            if (!invoices.ContainsKey(invoiceId)) continue;

                            invoices[invoiceId].Details.Add(new InvoiceDetailViewModel
                            {
                                ProductName = reader["product_name"].ToString(),
                                Category = reader["category"].ToString(),
                                SerialNumber = reader["serial_number"].ToString(),
                                Quantity = (int)reader["quantity"],
                                UnitPrice = (decimal)reader["unit_price"]
                            });
                        }
                    }
                }

                result.IsFound = true;
                result.Invoices.AddRange(invoiceList);
            }

            return result;
        }
    }
}
