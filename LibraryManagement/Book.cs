using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        public string Category { get; set; }

        public string ISBN { get; set; }

        public int TotalQuantity { get; set; }

        public int AvailableQuantity { get; set; }

        public DateTime CreatedDate { get; set; }

        // Navigation Property
        public ICollection<IssuedBook> IssuedBooks { get; set; }
    }
}
