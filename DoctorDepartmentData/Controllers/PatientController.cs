using DoctorDepartmentData.Data;
using DoctorDepartmentData.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoctorDepartmentData.Controllers
{
    public class PatientController : Controller
    {
        AppDbContext db = new AppDbContext();

        public IActionResult AllPatients()
        {
            var all = db.Patient.ToList();

            return View(all);
        }

        public IActionResult Details(int id)
        {
            var patient = db.Patient
                .FirstOrDefault(p => p.PatientID == id);

            return View(patient);
        }

        public IActionResult DeletePatient(int id)
        {
            var treatments = db.Treatment
                .Where(t => t.PatientID == id)
                .ToList();

            db.Treatment.RemoveRange(treatments);

            var patient = db.Patient
                .FirstOrDefault(p => p.PatientID == id);

            db.Patient.Remove(patient);

            db.SaveChanges();

            return RedirectToAction("AllPatients");
        }

        [HttpGet]
        public IActionResult AddPatient()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveAdd(Patient patient)
        {
            if (ModelState.IsValid)
            {
                db.Patient.Add(patient);
                db.SaveChanges();

                return RedirectToAction("AllPatients");
            }

            return View("AddPatient", patient);
        }

        public IActionResult Edit(int id)
        {
            var patient = db.Patient
                .FirstOrDefault(p => p.PatientID == id);

            return View(patient);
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