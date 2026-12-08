namespace Library.Models {
    public class Reservation {
        public int Id { get; set; }

        public int UserId { get; set; }

        public required string GoogleBookId { get; set; }

        public DateTime ReservedAt { get; set; }
    }
}
