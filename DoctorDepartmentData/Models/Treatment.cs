using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorDepartmentData.Models
{
    public class Treatment
    {
        [Key]
        public int TreatmentID { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        [ForeignKey("Doctor")]
        public int? DoctorID { get; set; }

        [Required(ErrorMessage = "Patient is required")]
        [ForeignKey("Patient")]
        public int? PatientID { get; set; }

        [Required(ErrorMessage = "Diagnosis is required")]
        public string Diagnosis { get; set; } = string.Empty;

        public Doctor? Doctor { get; set; }

        public Patient? Patient { get; set; }
    }
}