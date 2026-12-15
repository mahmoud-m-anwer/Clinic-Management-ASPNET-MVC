using DoctorDepartmentData.Data;
using DoctorDepartmentData.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorDepartmentData.Controllers
{
    public class DoctorController : Controller
    {
        AppDbContext db = new AppDbContext();

        public IActionResult AllDoctors()
        {
            var all = db.Doctor
                .Include(d => d.Department)
                .ToList();

            return View(all);
        }

        public IActionResult Details(int id)
        {
            var doctor = db.Doctor
                .Include(d => d.Department)
                .FirstOrDefault(d => d.DoctorID == id);

            return View(doctor);
        }

        public IActionResult DeleteDoctor(int id)
        {
            var treatments = db.Treatment
                .Where(t => t.DoctorID == id)
                .ToList();

            db.Treatment.RemoveRange(treatments);

            var doctor = db.Doctor
                .FirstOrDefault(d => d.DoctorID == id);

            db.Doctor.Remove(doctor);

            db.SaveChanges();

            return RedirectToAction("AllDoctors");
        }

        [HttpGet]
        public IActionResult AddDoctor()
        {
            var Departments = db.Department.ToList();

            ViewBag.Depts = Departments;

            return View();
        }

        [HttpPost]
        public IActionResult SaveAdd(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                db.Doctor.Add(doctor);
                db.SaveChanges();

                return RedirectToAction("AllDoctors");
            }

            var Departments = db.Department.ToList();

            ViewBag.Depts = Departments;

            return View("AddDoctor", doctor);
        }

        public IActionResult Edit(int id)
        {
            var doctor = db.Doctor
                .FirstOrDefault(d => d.DoctorID == id);

            var Departments = db.Department.ToList();

            ViewBag.Depts = Departments;

            return View(doctor);
        }

        [HttpPost]
        public IActionResult SaveEdit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                db.Doctor.Update(doctor);
                db.SaveChanges();

                return RedirectToAction("AllDoctors");
            }

            var Departments = db.Department.ToList();

            ViewBag.Depts = Departments;

            return View("Edit", doctor);
        }
    }
}