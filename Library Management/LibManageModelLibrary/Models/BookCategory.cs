namespace LibManageModelLibrary.Models
{
    public class BookCategory
    {
        public int CategoryId { get; set; } // PK 
        public string Category_Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Book>? Books { get; set; }
    }
}