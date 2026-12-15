using DoctorDepartmentData.Data;
using DoctorDepartmentData.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorDepartmentData.Controllers
{
    public class DepartmentController : Controller
    {
        AppDbContext db = new AppDbContext();

        public IActionResult AllDepartments()
        {
            var all = db.Department.ToList();

            return View(all);
        }

        public IActionResult Details(int id)
        {
            var department = db.Department
                .Include(d => d.Doctors)
                .FirstOrDefault(d => d.DepartmentID == id);

            return View(department);
        }

        public IActionResult DeleteDepartment(int id)
        {
            var department = db.Department
                .Where(d => d.DepartmentID == id)
                .FirstOrDefault();

            db.Department.Remove(department);
            db.SaveChanges();

            return RedirectToAction("AllDepartments");
        }

        [HttpGet]
        public IActionResult AddDepartment()
        {
            var Doctors = db.Doctor.ToList();

            ViewBag.Doctors = Doctors;

            return View();
        }

        [HttpPost]
        public IActionResult SaveAdd(Department department, int[] DoctorIDs)
        {
            if (ModelState.IsValid)
            {
                db.Department.Add(department);
                db.SaveChanges();

                if (DoctorIDs != null)
                {
                    foreach (var doctorID in DoctorIDs)
                    {
                        var doctor = db.Doctor
                            .FirstOrDefault(d => d.DoctorID == doctorID);

                        if (doctor != null)
                        {
                            doctor.DepartmentID = department.DepartmentID;
                        }
                    }

                    db.SaveChanges();
                }

                return RedirectToAction("AllDepartments");
            }

            var Doctors = db.Doctor.ToList();

            ViewBag.Doctors = Doctors;

            return View("AddDepartment", department);
        }

        public IActionResult Edit(int id)
        {
            var department = db.Department
                .Include(d => d.Doctors)
                .FirstOrDefault(d => d.DepartmentID == id);

            var Doctors = db.Doctor.ToList();

            ViewBag.Doctors = Doctors;

            return View(department);
        }

        [HttpPost]
        public IActionResult SaveEdit(Department department, int[] DoctorIDs)
        {
            if (ModelState.IsValid)
            {
                db.Department.Update(department);
                db.SaveChanges();

                var Doctors = db.Doctor
                    .Where(d => d.DepartmentID == department.DepartmentID)
                    .ToList();

                foreach (var doctor in Doctors)
                {
                    doctor.DepartmentID = null;
                }

                if (DoctorIDs != null)
                {
                    foreach (var doctorID in DoctorIDs)
                    {
                        var doctor = db.Doctor
                            .FirstOrDefault(d => d.DoctorID == doctorID);

                        if (doctor != null)
                        {
                            doctor.DepartmentID = department.DepartmentID;
                        }
                    }
                }

                db.SaveChanges();

                return RedirectToAction("AllDepartments");
            }

            var AllDoctors = db.Doctor.ToList();

            ViewBag.Doctors = AllDoctors;

            return View("Edit", department);
        }
    }
}