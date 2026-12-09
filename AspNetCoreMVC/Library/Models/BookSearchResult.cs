namespace Library.Models {
    public class BookSearchResult {
        public int Id { get; set; }
        public string Title { get; set; } = "";

        public string Author { get; set; } = "";

        public string Description { get; set; } = "";

        public string ThumbnailUrl { get; set; } = "";
        public string Category { get; set; } = "";
        public bool IsLoaned { get; set; }

    }
}
