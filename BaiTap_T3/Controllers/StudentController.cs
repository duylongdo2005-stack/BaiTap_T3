using Microsoft.AspNetCore.Mvc;
using BaiTap_T3.Models;
using System.Collections.Generic;
using System.Linq;

namespace BaiTap_T3.Controllers
{
    public class StudentController : Controller
    {
        // Danh sách tĩnh để lưu trữ sinh viên đã đăng ký
        private static List<Student> registeredStudents = new List<Student>();

        // GET: /Student/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Student/ShowKQ
        [HttpPost]
        public IActionResult ShowKQ(Student student)
        {
            // Lưu sinh viên vào danh sách
            registeredStudents.Add(student);

            // Đếm số lượng sinh viên đăng ký cùng ngành (bao gồm cả sinh viên vừa đăng ký)
            int count = registeredStudents.Count(s => s.ChuyenNganh == student.ChuyenNganh);

            // Truyền số lượng sang View
            ViewBag.SoLuongCungNganh = count;

            return View(student);
        }
    }
}
