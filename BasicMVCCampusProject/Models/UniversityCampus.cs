using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BasicMVCCampusProject.Models
{
    public class UniversityCampus
    {
        [Key] 
        public int ID { get; set; }

        [Required(ErrorMessage = "Campus name is required")]
        [StringLength(100)]
        public string Name { get; set; }

      
        public ICollection<Student> Students { get; set; }
    }
}