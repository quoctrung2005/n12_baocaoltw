<div align="center">

# WEBSITE BÁN HÀNG THỜI TRANG

Website thương mại điện tử được xây dựng bằng **ASP.NET MVC 5**, hỗ trợ khách hàng mua sắm trực tuyến và cung cấp hệ thống quản trị dành cho nhân viên, quản lý.

![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5.2.7-512BD4?style=for-the-badge&logo=dotnet)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=for-the-badge&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Bootstrap-Responsive_UI-7952B3?style=for-the-badge&logo=bootstrap)

</div>

---

## Giới thiệu

Dự án xây dựng một website bán hàng thời trang theo mô hình **MVC – Model, View, Controller**. Hệ thống gồm hai khu vực chính:

- **Khách hàng:** đăng ký, đăng nhập, xem sản phẩm, quản lý giỏ hàng, đặt hàng và thanh toán.
- **Nhân viên/Quản lý:** quản lý sản phẩm, danh mục, đơn hàng, tài khoản, bài viết, tin tức và thống kê doanh thu.

Dự án phù hợp để thực hành ASP.NET MVC, Entity Framework, SQL Server và làm sản phẩm minh họa trong CV.

---

## Chức năng chính

### Khách hàng

- Đăng ký tài khoản.
- Đăng nhập và đăng xuất.
- Xem danh sách, danh mục và sản phẩm bán chạy.
- Xem thông tin chi tiết sản phẩm.
- Thêm sản phẩm vào giỏ hàng.
- Thay đổi số lượng hoặc xóa sản phẩm khỏi giỏ hàng.
- Nhập thông tin nhận hàng và đặt hàng.
- Thanh toán trực tuyến qua VNPay.
- Xem thông tin liên hệ của cửa hàng.

### Nhân viên và quản lý

- Đăng nhập trang quản trị.
- Thống kê doanh thu và lợi nhuận.
- Thêm, sửa, xóa sản phẩm.
- Quản lý danh mục sản phẩm.
- Theo dõi và cập nhật trạng thái đơn hàng.
- Quản lý tài khoản người dùng.
- Quản lý bài viết và tin tức.

---

## Công nghệ sử dụng

| Công nghệ | Mục đích |
|---|---|
| ASP.NET MVC 5.2.7 | Xây dựng ứng dụng theo mô hình MVC |
| .NET Framework 4.8 | Nền tảng chạy dự án |
| C# | Ngôn ngữ lập trình phía máy chủ |
| Entity Framework 6.2 | Truy vấn và thao tác dữ liệu |
| SQL Server | Lưu trữ cơ sở dữ liệu |
| ASP.NET Identity | Đăng nhập, xác thực và phân quyền |
| Bootstrap, HTML, CSS | Xây dựng giao diện responsive |
| JavaScript, jQuery, AJAX | Xử lý tương tác phía người dùng |
| AdminLTE | Giao diện trang quản trị |
| CKEditor, CKFinder | Soạn thảo nội dung và quản lý hình ảnh |
| PagedList.Mvc | Phân trang danh sách dữ liệu |
| VNPay | Thanh toán trực tuyến |

---

## Kiến trúc hệ thống

### Sơ đồ Use Case

<div align="center">
  <img src="docs/use-case.png" alt="Sơ đồ Use Case" width="85%"/>
</div>

### Sơ đồ cơ sở dữ liệu

<div align="center">
  <img src="docs/erd.png" alt="Sơ đồ cơ sở dữ liệu ERD" width="95%"/>
</div>

---

# Hình ảnh demo

## Giao diện khách hàng

### Đăng nhập và đăng ký

<table>
  <tr>
    <td width="50%" align="center"><b>Đăng nhập</b></td>
    <td width="50%" align="center"><b>Đăng ký</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/01-dang-nhap.png" alt="Trang đăng nhập" width="100%"/></td>
    <td><img src="screenshots/02-dang-ky.png" alt="Trang đăng ký" width="100%"/></td>
  </tr>
</table>

### Trang chủ và danh mục sản phẩm

<table>
  <tr>
    <td width="50%" align="center"><b>Sản phẩm bán chạy</b></td>
    <td width="50%" align="center"><b>Danh mục sản phẩm</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/03-san-pham-ban-chay.png" alt="Sản phẩm bán chạy" width="100%"/></td>
    <td><img src="screenshots/04-danh-muc-san-pham.png" alt="Danh mục sản phẩm" width="100%"/></td>
  </tr>
</table>

### Chi tiết sản phẩm và giỏ hàng

<table>
  <tr>
    <td width="50%" align="center"><b>Chi tiết sản phẩm</b></td>
    <td width="50%" align="center"><b>Giỏ hàng</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/05-chi-tiet-san-pham.png" alt="Chi tiết sản phẩm" width="100%"/></td>
    <td><img src="screenshots/06-gio-hang.png" alt="Giỏ hàng" width="100%"/></td>
  </tr>
</table>

### Thanh toán

<table>
  <tr>
    <td width="50%" align="center"><b>Thông tin thanh toán</b></td>
    <td width="50%" align="center"><b>Thanh toán VNPay</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/07-thanh-toan.png" alt="Trang thanh toán" width="100%"/></td>
    <td><img src="screenshots/08-thanh-toan-vnpay.png" alt="Thanh toán VNPay" width="100%"/></td>
  </tr>
</table>

### Thông tin liên hệ

<div align="center">
  <img src="screenshots/09-lien-he.png" alt="Trang thông tin liên hệ" width="90%"/>
</div>

---

## Giao diện quản trị

### Thống kê doanh thu

<div align="center">
  <img src="screenshots/10-thong-ke-doanh-thu.png" alt="Thống kê doanh thu" width="95%"/>
</div>

### Quản lý sản phẩm và danh mục

<table>
  <tr>
    <td width="50%" align="center"><b>Quản lý sản phẩm</b></td>
    <td width="50%" align="center"><b>Quản lý danh mục</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/11-quan-ly-san-pham.png" alt="Quản lý sản phẩm" width="100%"/></td>
    <td><img src="screenshots/12-quan-ly-danh-muc.png" alt="Quản lý danh mục sản phẩm" width="100%"/></td>
  </tr>
</table>

### Quản lý đơn hàng và tài khoản

<table>
  <tr>
    <td width="50%" align="center"><b>Quản lý đơn hàng</b></td>
    <td width="50%" align="center"><b>Quản lý tài khoản</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/13-quan-ly-don-hang.png" alt="Quản lý đơn hàng" width="100%"/></td>
    <td><img src="screenshots/14-quan-ly-tai-khoan.png" alt="Quản lý tài khoản" width="100%"/></td>
  </tr>
</table>

### Quản lý nội dung

<table>
  <tr>
    <td width="50%" align="center"><b>Quản lý bài viết</b></td>
    <td width="50%" align="center"><b>Quản lý tin tức</b></td>
  </tr>
  <tr>
    <td><img src="screenshots/15-quan-ly-bai-viet.png" alt="Quản lý bài viết" width="100%"/></td>
    <td><img src="screenshots/16-quan-ly-tin-tuc.png" alt="Quản lý tin tức" width="100%"/></td>
  </tr>
</table>

---

## Cấu trúc dự án

```text
n12_baocaoltw/
├── BanHangThoiTrangMVC.sln
├── BanHangThoiTrangMVC/
│   ├── Areas/
│   │   └── Admin/
│   ├── App_Start/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── Content/
│   ├── Scripts/
│   ├── Global.asax
│   ├── packages.config
│   └── Web.config
├── AdminLTE-master/
├── coloshop-master/
├── BanHangThoiTrangMVC.bak
├── proc sp_Thongke.sql
├── docs/
├── screenshots/
└── README.md
```

---

## Hướng dẫn cài đặt

### 1. Yêu cầu

- Visual Studio 2019 hoặc Visual Studio 2022.
- .NET Framework 4.8.
- SQL Server.
- SQL Server Management Studio.

### 2. Tải dự án

```bash
git clone https://github.com/quoctrung2005/n12_baocaoltw.git
cd n12_baocaoltw
```

### 3. Khôi phục cơ sở dữ liệu

1. Mở SQL Server Management Studio.
2. Nhấn chuột phải vào `Databases`.
3. Chọn `Restore Database`.
4. Chọn file `BanHangThoiTrangMVC.bak`.
5. Hoàn tất quá trình khôi phục.

### 4. Cấu hình chuỗi kết nối

Mở file:

```text
BanHangThoiTrangMVC/Web.config
```

Cập nhật connection string để phù hợp với SQL Server trên máy.

> Không đưa mật khẩu SQL Server, API Key hoặc thông tin tài khoản thật lên repository công khai.

### 5. Khôi phục thư viện

Mở dự án bằng Visual Studio, sau đó:

```text
Solution → Restore NuGet Packages
```

Hoặc chạy trong Package Manager Console:

```powershell
Update-Package -Reinstall
```

### 6. Chạy dự án

1. Mở `BanHangThoiTrangMVC.sln`.
2. Đặt `BanHangThoiTrangMVC` làm Startup Project.
3. Nhấn `Ctrl + F5` hoặc chạy bằng IIS Express.

---

## Thành viên

- **Nguyễn Quốc Trung**
- **Võ Huỳnh Duy**
- **Nhóm 12 – Học phần Lập trình Web**

---

<div align="center">

Dự án được thực hiện phục vụ mục đích học tập và thực hành lập trình web.

</div>
