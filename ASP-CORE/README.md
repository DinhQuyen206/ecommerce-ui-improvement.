# ASP.NET Core MVC – Movie Store

**MSSV:** 31241025748  
**Sinh viên:** Đặng Đình Quyến  
**Môn học:** Phát triển ứng dụng thương mại điện tử  
**Dự án:** `31241025748_DangDinhQuyen`

## 1. Giới thiệu

Movie Store là bài thực hành website cửa hàng phim xây dựng bằng **ASP.NET Core MVC (.NET 10)**. Ứng dụng quản lý phim, thể loại, hình ảnh, giỏ hàng và quy trình đặt hàng. Giao diện danh sách sản phẩm sử dụng Bootstrap và hỗ trợ thiết bị di động.

**Website triển khai:** http://mvcquyen31241025748.somee.com

## 2. Công nghệ

- .NET 10, C#, ASP.NET Core MVC và Razor Views
- Entity Framework Core + Microsoft SQL Server + Migrations
- ASP.NET Core Identity, Session
- HTML, CSS, JavaScript, Bootstrap, jQuery
- MailKit để gửi email xác nhận đơn hàng qua SMTP (khi cấu hình được cung cấp)
- Somee Hosting (IIS / ASP.NET Core)

## 3. Các chức năng chính

- Danh sách phim với poster, tóm tắt, giá, xếp hạng, ngày phát hành và thể loại
- CRUD phim và thể loại; kiểm tra dữ liệu đầu vào
- Upload ảnh vào `wwwroot/images` và ảnh mặc định
- Giỏ hàng sử dụng Session; Checkout, lưu hóa đơn và chi tiết hóa đơn
- Gửi email xác nhận đơn hàng khi đã cấu hình SMTP
- Trang Identity đăng nhập/đăng ký; giao diện responsive cho danh sách phim

> Đây là bài thực hành. Chức năng tạo/sửa/xóa chưa được phân quyền quản trị đầy đủ; không nên dùng làm cửa hàng công khai thực tế nếu chưa bổ sung phân quyền và kiểm thử bảo mật.

## 4. Cấu trúc thư mục

```text
ASP-CORE/
├── README.md
├── .gitignore
├── SourceCode/
│   └── 31241025748_DangDinhQuyen/
│       ├── Areas/Identity/
│       ├── Controllers/
│       ├── Data/
│       ├── Extension/
│       ├── Migrations/
│       ├── Models/
│       ├── Properties/
│       ├── Validation/
│       ├── Views/
│       ├── wwwroot/
│       ├── Program.cs
│       ├── appsettings.example.json
│       └── 31241025748_DangDinhQuyen.csproj
└── Report/
    ├── README.md
    └── images/
```

## 5. Chuẩn bị môi trường

Yêu cầu **.NET SDK 10** và quyền truy cập SQL Server. Mở terminal trong thư mục:

```powershell
cd ASP-CORE/SourceCode/31241025748_DangDinhQuyen
dotnet --version
dotnet restore
```

### Cấu hình CSDL và Gmail bằng User Secrets

Gói GitHub **không chứa `appsettings.json` thật** vì file này có chuỗi kết nối SQL Server. File `appsettings.example.json` là mẫu để tham khảo. Để chạy local, cấu hình bằng User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=YOUR_DATABASE;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
dotnet user-secrets set "Email:Address" "YOUR_GMAIL@gmail.com"
dotnet user-secrets set "Email:AppPassword" "YOUR_GMAIL_APP_PASSWORD"
```

- `Email` là tùy chọn nếu chỉ muốn thử các chức năng không cần gửi email.
- **Không bao giờ thay giá trị mẫu bằng mật khẩu thật rồi commit lên GitHub.**
- Nếu chạy **trên hosting**, sử dụng biến môi trường hoặc cấu hình bí mật chỉ lưu trên hosting, không đưa lên repository.
- Trong bản có sẵn, chương trình yêu cầu `ConnectionStrings:DefaultConnection` ngay khi khởi động. Hãy thiết lập trước khi chạy.

### Áp dụng Migrations và chạy

```powershell
dotnet tool install --global dotnet-ef --version 10.0.*
dotnet ef database update
dotnet run --launch-profile https
```

Nếu máy đã cài `dotnet-ef`, có thể thay `install` bằng `update`. Chỉ áp dụng migration cho cơ sở dữ liệu của mình. Truy cập URL localhost in trong terminal (profile mặc định dùng `https://localhost:7185`).

## 6. Dữ liệu và hình ảnh

Repository chỉ có các ảnh nằm trong thư mục nguồn được gửi khi đóng gói. **Những poster được upload trực tiếp lên Somee sau khi publish có thể chưa có trong source ZIP**. Khi phục hồi website, cần kiểm tra `PicturePath` trong CSDL và bổ sung các ảnh tương ứng trong `wwwroot/images` nếu cần.

CSDL sản phẩm, hóa đơn và thể loại được lưu trên SQL Server, **không được xuất kèm thông tin khách hàng** trong repository này.

## 7. GitHub và nộp bài

- Đặt thư mục `ASP-CORE` vào **repository GitHub hiện có**, không tạo repo mới.
- Tại `Report/`, bổ sung `BaiTap_CaNhan_ASP_CORE_LMS.docx` và ảnh chụp thực tế theo yêu cầu đề bài.
- Không commit `bin/`, `obj/`, thư mục Publish, mật khẩu SQL/Gmail hay `appsettings.json` thật.

## 8. Một số lỗi đã xử lý trong quá trình làm bài

- Cấu hình SQL Server, dùng EF Core Migrations.
- Sửa lỗi gửi Gmail SMTP bằng App Password.
- Publish gọn hơn để đáp ứng giới hạn dung lượng Somee.
- Khắc phục lỗi IIS startup bằng cấu hình hosting phù hợp.
- Phục vụ file tĩnh khi ảnh được upload sau khi Publish bằng `UseStaticFiles()`.
