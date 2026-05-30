using ContractSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractSystem.Controllers
{
    public class StudentController : Controller
    {
        // Use the same in-memory lists from CourseController by accessing a static holder would be ideal
        // For simplicity, recreate a small access to existing data via temp static reference using reflection-like access
        private static System.Reflection.FieldInfo? _studentsField = typeof(CourseController).GetField("_students", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        private static System.Reflection.FieldInfo? _coursesField = typeof(CourseController).GetField("_courses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

        private static List<Student> Students => (List<Student>?)_studentsField?.GetValue(null) ?? new List<Student>();
        private static List<Course> Courses => (List<Course>?)_coursesField?.GetValue(null) ?? new List<Course>();

        public IActionResult Index()
        {
            ViewBag.Students = Students;
            return View();
        }

        public IActionResult Details(int id)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return NotFound();
            return View(s);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            model.Id = Students.Any() ? Students.Max(x => x.Id) + 1 : 1;
            Students.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        public IActionResult Edit(Student model)
        {
            if (!ModelState.IsValid) return View(model);
            var s = Students.FirstOrDefault(x => x.Id == model.Id);
            if (s == null) return NotFound();
            s.Name = model.Name;
            s.StudentNumber = model.StudentNumber;
            s.CreditLimit = model.CreditLimit;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var s = Students.FirstOrDefault(x => x.Id == id);
            if (s != null) Students.Remove(s);
            return RedirectToAction("Index");
        }
    }
}