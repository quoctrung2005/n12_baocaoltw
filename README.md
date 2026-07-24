<div align="center">

👗 WEBSITE BÁN HÀNG THỜI TRANG

Website thương mại điện tử được xây dựng bằng ASP.NET MVC 5, hỗ trợ khách hàng xem sản phẩm, mua hàng trực tuyến và trang quản trị dành cho Admin.

<img src="BanHangThoiTrangMVC/Content/assets/images/Banner_1.png" alt="Banner website bán hàng thời trang" width="100%"/>

<br/>



</div>

📌 Giới thiệu

Dự án Website bán hàng thời trang được phát triển theo mô hình MVC – Model, View, Controller.

Hệ thống gồm hai khu vực chính:

Khách hàng: xem sản phẩm, tìm kiếm, đăng ký, đăng nhập, thêm sản phẩm vào giỏ hàng và đặt hàng.

Quản trị viên: quản lý sản phẩm, danh mục, hình ảnh, bài viết, đơn hàng và thống kê doanh thu.

Dự án phù hợp để học tập, thực hành ASP.NET MVC và làm sản phẩm minh họa trong CV.

✨ Chức năng chính

👤 Khách hàng

Đăng ký tài khoản.

Đăng nhập và đăng xuất.

Xem danh sách sản phẩm.

Xem sản phẩm theo danh mục.

Tìm kiếm sản phẩm theo tên.

Xem thông tin chi tiết sản phẩm.

Xem sản phẩm mới và sản phẩm khuyến mãi.

Thêm sản phẩm vào giỏ hàng.

Cập nhật số lượng sản phẩm.

Xóa một hoặc toàn bộ sản phẩm khỏi giỏ hàng.

Nhập thông tin nhận hàng và đặt hàng.

Lựa chọn hình thức thanh toán.

Nhận thông tin xác nhận đơn hàng.

🛠️ Quản trị viên

Đăng nhập trang quản trị.

Quản lý danh mục sản phẩm.

Quản lý sản phẩm.

Quản lý nhiều hình ảnh cho sản phẩm.

Quản lý danh mục bài viết.

Quản lý tin tức và bài viết.

Xem và cập nhật trạng thái đơn hàng.

Thống kê doanh thu, lợi nhuận theo khoảng thời gian.

🖼️ Hình ảnh trong dự án

Banner trang chủ

<div align="center">
  <img src="BanHangThoiTrangMVC/Content/assets/images/banner_1.jpg" alt="Banner trang chủ" width="90%"/>
</div>

Khu vực khuyến mãi

<div align="center">
  <img src="BanHangThoiTrangMVC/Content/assets/images/deal_ofthe_week.png" alt="Sản phẩm khuyến mãi" width="65%"/>
</div>

Một số sản phẩm mẫu

<table>
  <tr>
    <td align="center">
      <img src="BanHangThoiTrangMVC/Content/assets/images/product_1.png" alt="Sản phẩm 1" width="220"/>
    </td>
    <td align="center">
      <img src="BanHangThoiTrangMVC/Content/assets/images/product_2.png" alt="Sản phẩm 2" width="220"/>
    </td>
    <td align="center">
      <img src="BanHangThoiTrangMVC/Content/assets/images/product_3.png" alt="Sản phẩm 3" width="220"/>
    </td>
  </tr>
</table>

Có thể bổ sung ảnh chụp màn hình thật của trang chủ, trang sản phẩm, giỏ hàng và trang Admin vào thư mục screenshots để README trực quan hơn.

🧰 Công nghệ sử dụng

Công nghệ

Mục đích

ASP.NET MVC 5

Xây dựng ứng dụng web theo mô hình MVC

.NET Framework 4.8

Nền tảng chạy dự án

Entity Framework 6

Truy vấn và thao tác dữ liệu

SQL Server

Lưu trữ dữ liệu

ASP.NET Identity

Đăng ký, đăng nhập và phân quyền

Bootstrap

Thiết kế giao diện responsive

jQuery và AJAX

Xử lý tương tác phía người dùng

PagedList.Mvc

Phân trang dữ liệu

CKEditor và CKFinder

Soạn thảo nội dung và quản lý ảnh

AdminLTE

Giao diện trang quản trị

📁 Cấu trúc dự án

n12_baocaoltw/
│
├── BanHangThoiTrangMVC.sln
├── BanHangThoiTrangMVC.bak
├── proc sp_Thongke.sql
│
├── BanHangThoiTrangMVC/
│   ├── Areas/
│   │   └── Admin/
│   │       ├── Controllers/
│   │       └── Views/
│   │
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── Content/
│   ├── Scripts/
│   ├── App_Start/
│   ├── Web.config
│   └── packages.config
│
├── AdminLTE-master/
└── coloshop-master/

🚀 Hướng dẫn cài đặt

1. Yêu cầu

Cài đặt các công cụ sau:

Visual Studio 2019 hoặc Visual Studio 2022.

.NET Framework 4.8.

SQL Server.

SQL Server Management Studio.

2. Tải mã nguồn

git clone https://github.com/quoctrung2005/n12_baocaoltw.git
cd n12_baocaoltw

3. Khôi phục cơ sở dữ liệu

Mở SQL Server Management Studio.

Chọn Databases → Restore Database.

Chọn file:

BanHangThoiTrangMVC.bak

Hoàn tất quá trình Restore.

4. Cập nhật chuỗi kết nối

Mở file:

BanHangThoiTrangMVC/Web.config

Cập nhật connectionString theo SQL Server trên máy:

<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=.;Initial Catalog=BanHangThoiTrangMVC;Integrated Security=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>

Tên connection string thực tế phải khớp với tên được sử dụng trong ApplicationDbContext.

5. Khôi phục thư viện NuGet

Trong Visual Studio:

Tools → NuGet Package Manager → Package Manager Console

Chạy:

Update-Package -Reinstall

Hoặc nhấn chuột phải vào Solution và chọn:

Restore NuGet Packages

6. Chạy dự án

Mở file BanHangThoiTrangMVC.sln.

Đặt BanHangThoiTrangMVC làm Startup Project.

Nhấn Ctrl + F5 hoặc nút IIS Express.

🔐 Lưu ý bảo mật

Không nên đưa các thông tin sau lên repository công khai:

Mật khẩu SQL Server.

Tài khoản quản trị thật.

API Key.

Thông tin thanh toán.

File chứa tài khoản và mật khẩu.

Nên thay thông tin nhạy cảm trong Web.config bằng dữ liệu mẫu trước khi commit lên GitHub.

👨‍💻 Tác giả

Nguyễn Quốc Trung

GitHub: quoctrung2005

Dự án phục vụ mục đích học tập và thực hành lập trình web ASP.NET MVC.

<div align="center">

⭐ Nếu thấy dự án hữu ích, hãy đánh dấu Star cho repository.

</div>
