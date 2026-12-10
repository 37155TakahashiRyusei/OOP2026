namespace Library.Models {
    public class Reservation {
        public int Id { get; set; }

        public string UserName { get; set; } = "";

        public string Title { get; set; } = "";

        public DateTime ReservedAt { get; set; }
    }
}