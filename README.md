# An Phát Computer

Website quản lý kho, bán hàng và bảo hành cho cửa hàng linh kiện máy tính, xây dựng bằng ASP.NET MVC 5.

## Chức năng

- Đăng ký, đăng nhập nhân viên.
- Quản lý sản phẩm và serial nhập/xuất kho.
- Lập và in hóa đơn bán hàng theo từng serial.
- Tra cứu lịch sử mua hàng.
- Tra cứu, lập và cập nhật phiếu bảo hành.

## Yêu cầu

- Visual Studio có hỗ trợ ASP.NET MVC 5 / .NET Framework 4.7.2.
- SQL Server Express.
- Database `AnPhatDB_Final`.

Kiểm tra connection string trong `demo_nmcnpm/Web.config`:

```xml
Data Source=.\SQLEXPRESS;Initial Catalog=AnPhatDB_Final;Integrated Security=True
```

## Chạy project

1. Mở file `demo_nmcnpm.sln` bằng Visual Studio.
2. Restore NuGet packages nếu cần.
3. Chọn `demo_nmcnpm` làm Startup Project.
4. Nhấn `F5` để chạy bằng IIS Express.

## Các trang chính

| Chức năng | URL |
|---|---|
| Đăng nhập | `/Account/Login` |
| Đăng ký | `/Account/Register` |
| Quản lý kho | `/InventoryDashboard/Home` |
| Sản phẩm | `/Product/Index` |
| Nhập kho | `/Inventory/Index` |
| Xuất kho | `/Inventory/Export` |
| Bán hàng | `/Sales/Create` |
| Tra cứu bảo hành | `/Warranty/Index` |
| Phiếu bảo hành | `/Warranty2/List` |
| Lịch sử mua hàng | `/PurchaseHistory/Index` |

Serial được nhập hoặc quét từ tem sản phẩm. Sau khi bán, serial được gắn với hóa đơn và bảo hành được tính 24 tháng từ ngày bán.
