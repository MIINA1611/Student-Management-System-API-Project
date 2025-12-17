using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myProject.Domain.Model
{
    public class Notification
    {
        public Guid Id { get; set; }
        public Guid Student_Id { get; set; }
        [ForeignKey("Student_Id")]
        public Student? Student { get; set; }
        public Guid Course_Id { get; set; }
        [ForeignKey("Course_Id")]
        public Course? Course { get; set; }
        public Guid Instructor_Id { get; set; }
        [ForeignKey("Instructor_Id")]
        public Instructor? Instructor { get; set; }
        // نوع التنبيه: (مثلاً 1=عاجل، 2=معلومة، 3=تحذير)
        public int Type_Alert { get; set; }
        // نص الرسالة: أهم حقل
        [Required(ErrorMessage = "Message content is required.")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters.")]
        public string Message { get; set; }
        public DateTime Created_At { get; set; }
        public int? Is_Read { get; set; }
    }
}
