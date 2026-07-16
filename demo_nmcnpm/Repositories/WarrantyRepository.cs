using System;
using System.Configuration;
using System.Data.SqlClient;
using demo_nmcnpm.Models;

namespace demo_nmcnpm.Repositories
{
    public class WarrantyRepository
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["AnPhatDB_Final"].ConnectionString;

        public WarrantyViewModel CheckWarranty(string serialNumber)
        {
            var result = new WarrantyViewModel { SerialNumber = serialNumber, IsFound = false };

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                const string sql = @"
                    SELECT pi.product_id, pi.import_date, pi.status AS product_status,
                           p.product_name, i.created_at AS sale_date
                    FROM tblProductItem pi
                    JOIN tblProduct p ON pi.product_id = p.product_id
                    LEFT JOIN tblInvoiceProductItem link ON link.product_item_id = pi.product_item_id
                    LEFT JOIN tblInvoice i ON i.invoice_id = link.invoice_id
                    WHERE pi.serial_number = @serial";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@serial", serialNumber);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.IsFound = true;
                            result.ProductId = (int)reader["product_id"];
                            result.ProductName = reader["product_name"].ToString();
                            result.ImportDate = (DateTime)reader["import_date"];
                            result.ProductStatus = reader["product_status"].ToString();
                            if (reader["sale_date"] == DBNull.Value)
                            {
                                result.Status = result.ProductStatus == "InStock"
                                    ? "Sản phẩm chưa bán, bảo hành chưa được kích hoạt"
                                    : "Không tìm thấy hóa đơn bán hàng";
                            }
                            else
                            {
                                result.SaleDate = (DateTime)reader["sale_date"];
                                result.ExpirationDate = result.SaleDate.Value.AddMonths(24);
                                result.Status = result.ExpirationDate >= DateTime.Now
                                    ? "Còn bảo hành"
                                    : "Đã hết hạn";
                            }
                        }
                    }
                }
            }

            return result;
        }
    }
}
