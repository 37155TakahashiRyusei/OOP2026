namespace Library.Models {
    public class LoanBook {
        public int Id { get; set; }

        public string UserName { get; set; } = "";

        public string Title { get; set; } = "";

        public DateTime LoanDate { get; set; }

        public bool IsReturned { get; set; }
    }
}