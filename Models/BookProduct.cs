
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Management.Models

{
    public class BookProduct
    {
        [Key]
        public int BookID { get; set; }
        public string? BookTitle { get; set; }
        public int ISBN { get; set; }
        public DateTime PublishedDate { get; set; }
        public string? Genre { get; set; }
        public int Price { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }

        [ForeignKey("Author")]
        public int AuthorID { get; set; }
        public Author? Author { get; set; }
    }
    
}
