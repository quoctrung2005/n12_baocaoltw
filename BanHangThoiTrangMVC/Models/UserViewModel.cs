using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BanHangThoiTrangMVC.Models
{
    public class UserViewModel
    {
        public string Id { get; set; }   // ✅ PHẢI LÀ STRING

        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public List<string> Role { get; set; }
        public bool IsActive { get; set; }
    }
}