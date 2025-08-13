using StudentInfoSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace StudentInfoSystem.ViewModel
{
    public class VMStudent
    {
        public int StudentID { get; set; }
        [DisplayName("Student Name")]
        [Required(ErrorMessage = "Name Required")]
        [StringLength(70)]
        public string StudentName { get; set; }

        [StringLength(10)]
        public string Gender { get; set; }

        [Column(TypeName = "date")]
        [DisplayName("Admission Date")]
        public DateTime? AdmissionDate { get; set; }

        [Required(ErrorMessage = "Email Required")]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-mail is not valid")]
        [StringLength(60)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Pleasee Enter Age")]
        [Range(18, 40, ErrorMessage = "Age Between 18 to 40")]
        public int? Age { get; set; }

        public int? CourseID { get; set; }

        public int? DepartmentID { get; set; }

        [StringLength(260)]
        public string Photo { get; set; }
        [DisplayName("Course Name ")]
        public virtual Course Course { get; set; }
    }
}