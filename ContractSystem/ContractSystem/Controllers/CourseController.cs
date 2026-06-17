using ContractSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractSystem.Controllers
{
    public class CourseController : Controller
    {
        private static List<Course> _courses = new()
        {
            new Course { Id=1, Code = "CHN101", Title = "國文", Credits = 2 },
            new Course { Id=2, Code = "ENG101", Title = "英文", Credits = 2 },
            new Course { Id=3, Code = "MAT101", Title = "數學", Credits = 3 },
            new Course { Id=4, Code = "PHY101", Title = "物理", Credits = 3 },
            new Course { Id=5, Code = "CHE101", Title = "化學", Credits = 3 },
            new Course { Id=6, Code = "HIS101", Title = "歷史", Credits = 2 },
            new Course { Id=7, Code = "ART101", Title = "美術", Credits = 1 },
        };

        private static List<Student> _students = new()
        {
            new Student { Id=1, Name = "Alice", StudentNumber = "S001", CreditLimit = 6, Username = "alice", Password = "pass1" },
            new Student { Id=2, Name = "Bob", StudentNumber = "S002", CreditLimit = 9, Username = "bob", Password = "pass2" },
        };

        public IActionResult Index()
        {
            // require login to view course list
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.Courses = _courses;
            return View();
        }

        // Course CRUD - Details
        public IActionResult Details(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        // Course CRUD - Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course model)
        {
            if (!ModelState.IsValid) return View(model);
            model.Id = _courses.Any() ? _courses.Max(c => c.Id) + 1 : 1;
            _courses.Add(model);
            return RedirectToAction("Index");
        }

        // Course CRUD - Edit
        public IActionResult Edit(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course model)
        {
            if (!ModelState.IsValid) return View(model);
            var course = _courses.FirstOrDefault(c => c.Id == model.Id);
            if (course == null) return NotFound();
            course.Code = model.Code;
            course.Title = model.Title;
            course.Credits = model.Credits;
            return RedirectToAction("Index");
        }

        // Course CRUD - Delete
        public IActionResult Delete(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _courses.FirstOrDefault(c => c.Id == id);
            if (course != null)
            {
                // remove from course list and unenroll from students
                _courses.Remove(course);
                foreach (var s in _students)
                {
                    s.EnrolledCourseIds.Remove(id);
                }
            }
            return RedirectToAction("Index");
        }

        public IActionResult Students()
        {
            // require login to view students/selection
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var sid = HttpContext.Session.GetInt32("StudentId");
            // show only the logged-in student's data
            var student = _students.FirstOrDefault(s => s.Id == sid.Value);
            if (student == null) return NotFound();

            ViewBag.Students = new List<Student> { student };
            ViewBag.Courses = _courses;
            return View();
        }

        // 匯出登入學生的選課資料為 CSV
        public IActionResult ExportEnrollments()
        {
            var sid = HttpContext.Session.GetInt32("StudentId");
            if (sid == null) return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == sid.Value);
            if (student == null) return NotFound();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("StudentId,Name,StudentNumber,CourseCode,CourseTitle,Credits");

            if (!student.EnrolledCourseIds.Any())
            {
                // no enrollments - still return header only
            }
            else
            {
                foreach (var cid in student.EnrolledCourseIds)
                {
                    var course = _courses.FirstOrDefault(c => c.Id == cid);
                    if (course != null)
                    {
                        // escape commas by quoting
                        string line = $"{student.Id},\"{student.Name}\",{student.StudentNumber},\"{course.Code}\",\"{course.Title}\",{course.Credits}";
                        sb.AppendLine(line);
                    }
                }
            }

            var bytes = System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            var fileName = $"enrollments_{student.StudentNumber}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        [HttpPost]
        public IActionResult Enroll(int studentId, int courseId)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == studentId);
            var course = _courses.FirstOrDefault(c => c.Id == courseId);
            if (student == null || course == null) return NotFound();

            // 計算目前已選學分
            var currentCredits = student.EnrolledCourseIds.Sum(cid => _courses.First(c => c.Id == cid).Credits);
            if (currentCredits + course.Credits > student.CreditLimit)
            {
                // 超過學分上限，顯示錯誤訊息
                TempData[$"EnrollError_{studentId}"] = "超過學分上限，無法選課";
                return RedirectToAction("Students");
            }

            if (!student.EnrolledCourseIds.Contains(courseId))
                student.EnrolledCourseIds.Add(courseId);

            return RedirectToAction("Students");
        }

        [HttpPost]
        public IActionResult Unenroll(int studentId, int courseId)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();
            student.EnrolledCourseIds.Remove(courseId);
            return RedirectToAction("Students");
        }

        // 調整學生學分上限頁面 (單一學生)
        public IActionResult AdjustCreditLimit(int studentId)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        public IActionResult AdjustCreditLimitPost(int studentId, int creditLimit)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();
            student.CreditLimit = creditLimit;
            return RedirectToAction("Students");
        }

        // 調整學分上限索引頁，列出學生以供選擇
        public IActionResult AdjustCreditLimits()
        {
            ViewBag.Students = _students;
            return View();
        }

        // 退選頁面，顯示每個學生和每門已選課程旁的退選按鈕
        public IActionResult UnenrollAll(int? studentId)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.Students = _students;
            ViewBag.Courses = _courses;
            ViewBag.SelectedStudentId = studentId;
            return View();
        }

        [HttpPost]
        public IActionResult UnenrollCourse(int studentId, int courseId)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return RedirectToAction("Login", "Auth");

            var student = _students.FirstOrDefault(s => s.Id == studentId);
            if (student == null) return NotFound();
            student.EnrolledCourseIds.Remove(courseId);
            return RedirectToAction("UnenrollAll", new { studentId = studentId });
        }
    }
}