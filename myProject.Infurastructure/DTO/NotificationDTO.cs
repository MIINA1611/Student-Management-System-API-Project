using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Infurastructure.DTO
{
    public class NotificationDTO
    {
        public Guid Student_Id { get; set; }
        public Guid Course_Id { get; set; }
        public int Type_Alert { get; set; }
        [Required(ErrorMessage = "Message content is required.")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters.")]
        public string Message { get; set; }
    }




}
