using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRTEST.Models.Entity
{
    public class Employee : EntityBase
    {
        public int?  UserId { get; set; }

        [Required( ErrorMessage ="Name is Required")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string? Email { get; set; }
        [Phone(ErrorMessage ="Invalid Phone Number")]
        public string? PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }
         public int? DeptID { get; set; }
        [ForeignKey(nameof(DeptID))]
        public virtual Department Department { get; set; }
    }
}
