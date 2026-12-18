# SEP Backend

Backend ASP.NET Core dùng .NET 10 SDK.

## Chạy trên máy

Mở thư mục chứa `SEP.Api.csproj` trong terminal và chạy

```powershell
dotnet run
```

Hoặc mở `SEP.Backend.sln` bằng Visual Studio 2026, chọn cấu hình `http` và nhấn **Ctrl+F5**.

Truy cập [http://localhost:5263](http://localhost:5263). Khi máy chủ chạy, trang sẽ hiện `SEP Backend is running.`.

## Kết nối PostgreSQL trên Aiven

Trong Visual Studio, nhấn chuột phải vào **SEP.Api** rồi chọn **Manage User Secrets**.
Thêm cấu hình sau vào `secrets.json` và thay các giá trị trong dấu `<>` bằng thông tin ở **Overview → Connection information** của Aiven.

```json
{
  "ConnectionStrings": {
    "Aiven": "Host=<host>;Port=<port>;Database=<database>;Username=<user>;Password=<password>;SSL Mode=Require;Maximum Pool Size=3;Timeout=10"
  }
}
```

Mỗi tiến trình API dùng tối đa 3 kết nối trong pool. Nếu đã tải chứng chỉ CA của dự án Aiven, thay `SSL Mode=Require` bằng `SSL Mode=VerifyFull;Root Certificate=C:/duong-dan/ca.pem` để xác thực cả chứng chỉ và tên máy chủ.

Khởi động lại API sau khi đổi cấu hình. Khi chạy ở chế độ Development, mở [kiểm tra PostgreSQL](http://localhost:5263/health/db). API chạy `SELECT 1` và trả trạng thái trong trường `database`.

- `200 connected` — PostgreSQL đã trả lời truy vấn.
- `503 not_configured` — Cần đặt `ConnectionStrings:Aiven` cho project này.
- `503 unavailable` — Kiểm tra trạng thái dịch vụ, thông tin đăng nhập, kết nối mạng và cấu hình TLS.

Khi triển khai, đặt biến môi trường `ConnectionStrings__Aiven` cho tiến trình backend. Giữ thông tin đăng nhập ngoài Git và frontend.
