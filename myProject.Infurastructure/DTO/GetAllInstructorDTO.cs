using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myProject.Domain.Model;

namespace myProject.Infurastructure.DTO
{
    public class GetAllInstructorDTO
    {
        public Guid Id { get; set; }
        public string User_Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public Guid Departmnet_Id { get; set; }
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
