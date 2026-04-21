using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRTEST.Models.Entity
{
    public class User : EntityBase
    {
        [Required(ErrorMessage ="Enter user name")]
        public string? UserName { get; set; }

        [PasswordPropertyText(true)]
        [Required(ErrorMessage = "Enter password")]
        public string? Password { get; set; }

        public int? EmpID { get; set; }
        [ForeignKey(nameof(EmpID))]
        public virtual Employee Employee { get; set; }
    }
}
