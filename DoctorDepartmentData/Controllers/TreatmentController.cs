using DoctorDepartmentData.Data;
using DoctorDepartmentData.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorDepartmentData.Controllers
{
    public class TreatmentController : Controller
    {
        AppDbContext db = new AppDbContext();

        public IActionResult AllTreatments()
        {
            var all = db.Treatment
                .Include(t => t.Doctor)
                .Include(t => t.Patient)
                .ToList();

            return View(all);
        }

        public IActionResult Details(int id)
        {
            var treatment = db.Treatment
                .Include(t => t.Doctor)
                .Include(t => t.Patient)
                .FirstOrDefault(t => t.TreatmentID == id);

            return View(treatment);
        }

        public IActionResult DeleteTreatment(int id)
        {
            var treatment = db.Treatment
                .Where(t => t.TreatmentID == id)
                .FirstOrDefault();

            db.Treatment.Remove(treatment);
            db.SaveChanges();

            return RedirectToAction("AllTreatments");
        }

        [HttpGet]
        public IActionResult AddTreatment()
        {
            var Doctors = db.Doctor.ToList();
            var Patients = db.Patient.ToList();

            ViewBag.Doctors = Doctors;
            ViewBag.Patients = Patients;

            return View();
        }

        [HttpPost]
        public IActionResult SaveAdd(Treatment treatment)
        {
            if (ModelState.IsValid)
            {
                db.Treatment.Add(treatment);
                db.SaveChanges();

                return RedirectToAction("AllTreatments");
            }

            var Doctors = db.Doctor.ToList();
            var Patients = db.Patient.ToList();

            ViewBag.Doctors = Doctors;
            ViewBag.Patients = Patients;

            return View("AddTreatment", treatment);
        }

        public IActionResult Edit(int id)
        {
            var treatment = db.Treatment
                .FirstOrDefault(t => t.TreatmentID == id);

            var Doctors = db.Doctor.ToList();
            var Patients = db.Patient.ToList();

            ViewBag.Doctors = Doctors;
            ViewBag.Patients = Patients;

            return View(treatment);
        }

        [HttpPost]
        public IActionResult SaveEdit(Treatment treatment)
        {
            if (ModelState.IsValid)
            {
                db.Treatment.Update(treatment);
                db.SaveChanges();

                return RedirectToAction("AllTreatments");
            }

            var Doctors = db.Doctor.ToList();
            var Patients = db.Patient.ToList();

            ViewBag.Doctors = Doctors;
            ViewBag.Patients = Patients;

            return View("Edit", treatment);
        }
    }
}