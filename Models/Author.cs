using System.ComponentModel.DataAnnotations;

namespace Book_Management.Models
{
    public class Author
    {
        [Key]
        public int ID { get; set; }
        public string? AuthorName { get; set; }
        public int AuthorNo { get; set; }
        public string? AuthorContry { get; set; }
        public bool AuthorExist { get; set; }

        public List<BookProduct> books { get; set; } = new List<BookProduct>();
    }
}
