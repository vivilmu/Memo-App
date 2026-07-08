public class MemoRequest
{
     public int UserId { get; set;}
     public int Id { get; set;}
        public string Seq { get; set;}
        public string Title { get; set;}
        public string? Type { get; set;}
        public bool Status { get; set;}
        public DateTime? StartDate {get; set;}
        public DateTime? DueDate {get; set;}
        // public DateTime? CreatedAt {get; set;}
        // public DateTime? UpdatedAt {get; set;}
}