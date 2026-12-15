using System.ComponentModel.DataAnnotations;

namespace DoctorDepartmentData.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [MinLength(3, ErrorMessage = "Department Name must be at least 3 characters")]
        public string DepartmentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}