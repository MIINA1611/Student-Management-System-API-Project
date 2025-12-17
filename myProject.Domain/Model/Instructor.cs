using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Instructor
    {
        public Guid Id { get; set; }
        public string User_Id { get; set; }
        [ForeignKey("User_Id")]
        public ApplicationUser? User { get; set; }
        public Guid Departmnet_Id { get; set; }
        [ForeignKey("Departmnet_Id")]
        public Department? Department { get; set; }
        // المكتب: (مثلاً "Room 305", "Building A")
        [Required(ErrorMessage = "Office location is required.")]
        [StringLength(50, ErrorMessage = "Office location cannot exceed 50 characters.")]
        public string Office { get; set; }
        // اللقب: (مثلاً "Professor", "Dr.", "Assistant")
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50, ErrorMessage = "Title cannot exceed 50 characters.")]
        public string Title { get; set; }
    }
}
