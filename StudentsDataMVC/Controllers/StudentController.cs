using Microsoft.AspNetCore.Mvc;
using StudentsDataMVC.Models;

namespace StudentsDataMVC.Controllers
{
    public class StudentController : Controller
    {
        private AppDb db;
        public StudentController()
        {
            db = new AppDb();
        }

        [HttpGet]
        public IActionResult AddStudent()
        {

            TempData["Message"] = "Student added successfully!";
            return View();
        }
        [HttpPost]
        public IActionResult AddStudent(StudentModel stu)
        {
            db.Students.Add(stu);
            int res = db.SaveChanges();
            TempData["Message"] = "Student added successfully!";
            if (res > 0)
            {
                RedirectToAction("GetStudent");
            }
            return View();
        }
        [HttpGet]
        public IActionResult GetStudent()
        {
            IEnumerable<StudentModel> students = from s in db.Students select s;
            return View(students);
        }
        [HttpGet]
        public IActionResult EditStudent(int id)
        {
            StudentModel student = db.Students.Find(id);
            return View(student);
        }
        [HttpPost]
        public IActionResult EditStudent(StudentModel stu)
        {
            db.Students.Update(stu);
            int res = db.SaveChanges();
            if (res > 0)
            {
                TempData["Message"] = "Student updated successfully!";
                return RedirectToAction("GetStudent");
            }
            return View();
        }

        [HttpGet]
        public IActionResult DeleteStudent(int id)
        {
            StudentModel student = (from s in db.Students where s.roll == id select s).FirstOrDefault();
            return View(student);
        }
        [HttpPost , ActionName("DeleteStudent")]
        public IActionResult DeleteStudentConfirmed(int id)
        {
            StudentModel student = db.Students.Find(id);
            db.Students.Remove(student);
            int res = db.SaveChanges();
            if (res > 0)
            {
                TempData["Message"] = "Student deleted successfully!";
                return RedirectToAction("GetStudent");
            }
            return View();
        }
        [HttpGet]
        public IActionResult DetailsStudent(int id)
        {
            StudentModel student = db.Students.Find(id);
            return View(student);
        }
    }
}

        