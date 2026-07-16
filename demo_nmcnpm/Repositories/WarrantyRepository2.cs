using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using demo_nmcnpm.Models;

namespace demo_nmcnpm.Repositories
{
    public class WarrantyRepository2
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["AnPhatDB_Final"].ConnectionString;

        private void EnsureCustomerExists(SqlConnection con, string phone)
        {
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM tblCustomer WHERE phone = @phone)
                    INSERT INTO tblCustomer (phone, full_name) VALUES (@phone, N'Khách hàng')";
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.ExecuteNonQuery();
            }
        }

        public string ValidateWarrantyRequest(string serial, string phone)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                const string sql = @"
                    SELECT pi.status, i.customer_phone, i.created_at,
                           CASE WHEN EXISTS (
                               SELECT 1 FROM tblWarrantyTicket wt
                               WHERE wt.serial_number = pi.serial_number
                                 AND wt.status NOT IN (N'Hoàn thành', N'Đã trả máy', N'Trả máy')
                           ) THEN 1 ELSE 0 END AS has_open_ticket
                    FROM tblProductItem pi
                    LEFT JOIN tblInvoiceProductItem link ON link.product_item_id = pi.product_item_id
                    LEFT JOIN tblInvoice i ON i.invoice_id = link.invoice_id
                    WHERE pi.serial_number = @serial";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@serial", serial);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return "Serial không tồn tại trong hệ thống.";
                        if (reader["created_at"] == DBNull.Value)
                            return "Serial chưa được bán hoặc không có hóa đơn bán hàng.";
                        if (!string.Equals(reader["customer_phone"].ToString(), phone, StringComparison.OrdinalIgnoreCase))
                            return "Số điện thoại không khớp với khách hàng trên hóa đơn.";
                        if (((DateTime)reader["created_at"]).AddMonths(24) < DateTime.Now)
                            return "Serial đã hết thời hạn bảo hành.";
                        if (Convert.ToInt32(reader["has_open_ticket"]) == 1)
                            return "Serial đang có một phiếu bảo hành chưa hoàn tất.";
                    }
                }
            }

            return null;
        }

        public bool CreateWarrantyTicket(CreateWarrantyViewModel model)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                const string sql = @"
                    INSERT INTO tblWarrantyTicket
                        (serial_number, customer_phone, user_id, issue_description, status, receive_date)
                    VALUES
                        (@serial, @phone, @userId, @issue, N'Đang xử lý', GETDATE())";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@serial", model.SerialNumber);
                    cmd.Parameters.AddWithValue("@phone", model.CustomerPhone);
                    cmd.Parameters.AddWithValue("@userId", model.UserId);
                    cmd.Parameters.AddWithValue("@issue", model.IssueDescription);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<WarrantyTicketViewModel> GetAllWarrantyTickets()
        {
            var list = new List<WarrantyTicketViewModel>();

            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                const string sql = @"
                    SELECT ticket_id, serial_number, customer_phone,
                           issue_description, status, receive_date, return_date
                    FROM tblWarrantyTicket
                    ORDER BY receive_date DESC";

                using (var cmd = new SqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new WarrantyTicketViewModel
                        {
                            TicketId = (int)reader["ticket_id"],
                            SerialNumber = reader["serial_number"].ToString(),
                            CustomerPhone = reader["customer_phone"].ToString(),
                            IssueDescription = reader["issue_description"].ToString(),
                            TicketStatus = reader["status"].ToString(),
                            ReceiveDate = (DateTime)reader["receive_date"],
                            ReturnDate = reader["return_date"] as DateTime?
                        });
                    }
                }
            }

            return list;
        }

        public bool UpdateWarrantyStatus(int ticketId, string newStatus)
        {
            using (var con = new SqlConnection(_conn))
            {
                con.Open();
                string sql;
                if (newStatus == "Hoàn thành" || newStatus == "Đã trả máy" || newStatus == "Trả máy")
                {
                    sql = @"UPDATE tblWarrantyTicket
                            SET status = @status, return_date = GETDATE()
                            WHERE ticket_id = @id";
                }
                else
                {
                    sql = @"UPDATE tblWarrantyTicket
                            SET status = @status
                            WHERE ticket_id = @id";
                }

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", ticketId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
