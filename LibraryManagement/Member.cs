using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }

        [Required]
        public string Name { get; set; }

        public string RegistrationNo { get; set; }

        public string Department { get; set; }

        public string Contact { get; set; }

        public string Email { get; set; }

        public DateTime JoinDate { get; set; }

        public bool Status { get; set; }

        // Navigation Property
        public ICollection<IssuedBook> IssuedBooks { get; set; }
    }
}
