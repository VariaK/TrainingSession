namespace LibManageModelLibrary.Models
{
    public class Book
    {
        public int BookId { get; set; } // PK 
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int? PublicationYear { get; set; }
        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; } // FK
        public BookCategory? Category { get; set; }
        public ICollection<BookCopy>? BookCopies { get; set; }
    }
}