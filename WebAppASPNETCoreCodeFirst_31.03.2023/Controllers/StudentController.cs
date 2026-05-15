using Microsoft.AspNetCore.Mvc;
using WebAppCoreMVCCodeFirst._24._03._2023_22.Models;

namespace WebAppASPNETCoreCodeFirst_31._03._2023.Controllers
{
    public class StudentController : Controller
    {
        Context c = new Context();

        public IActionResult Index()
        {
            var values = c.Students.ToList();

            return View(values);
        }

        [HttpGet]
        public IActionResult newStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult newStudent(Student d)
        {
            c.Students.Add(d);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult removeStudent(int id)
        {
            var stu = c.Students.Find(id);
            if (stu == null)
            {
                return RedirectToAction("Index");
            }
            else
            {

                c.Students.Remove(stu);
                c.SaveChanges();
                return RedirectToAction("Index");
            }

        }
        public IActionResult updateStudent(int id)
        {
            var stu = c.Students.Find(id);
            //c.Departments.Remove(dept);
            //c.SaveChanges();
            return View("updateStudent", stu);
        }
        public IActionResult updateSaveStudent(Student d)
        {
            var stu = c.Students.Find(d.StudentdsID);

            stu.StudentdsName = d.StudentdsName;
            stu.StudentdsSurname = d.StudentdsSurname;
            stu.StudentdsNo = d.StudentdsNo;
            stu.DepartmentID = d.DepartmentID;

            c.SaveChanges();

            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult detailsStudent(int id)
        {
            var stu = c.Students.Find(id);
            return View("detailsStudent", stu);
        }
    }
}
