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
                    SELECT pi.product_id, pi.import_date, p.product_name
                    FROM tblProductItem pi
                    JOIN tblProduct p ON pi.product_id = p.product_id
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
                            result.ExpirationDate = result.ImportDate.AddMonths(24);
                            result.Status = result.ExpirationDate >= DateTime.Now ? "Còn bảo hành" : "Đã hết hạn";
                        }
                    }
                }
            }

            return result;
        }
    }
}
