using ContractSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractSystem.Controllers
{
    public class AuthController : Controller
    {
        private static System.Reflection.FieldInfo? _studentsField = typeof(CourseController).GetField("_students", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        private static List<Student> Students => (List<Student>?)_studentsField?.GetValue(null) ?? new List<Student>();

        public IActionResult Login()
        {
            // if already logged in, redirect
            if (HttpContext.Session.GetInt32("StudentId") != null)
                return RedirectToAction("Students", "Course");
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = Students.FirstOrDefault(s => s.Username == username && s.Password == password);
            if (user == null)
            {
                ViewBag.Error = "帳號或密碼錯誤";
                return View();
            }

            // 使用 Session 存放使用者 Id
            HttpContext.Session.SetInt32("StudentId", user.Id);
            return RedirectToAction("Students", "Course");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("StudentId");
            return RedirectToAction("Login");
        }
    }
}
