using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasicMVCCampusProject.Models
{
    public class Student
    {
        [Key] 
        public int ID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

       
        [ForeignKey("Campus")]
        public int UniversityCampusId { get; set; }

      
        public UniversityCampus Campus { get; set; }
    }
}