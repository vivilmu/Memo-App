public class MemoRequest
{
     public int UserId { get; set;}
//      public int Id { get; set;}
        public int Seq { get; set;}
        public string Title { get; set;}
        public string? Type { get; set;}
        public bool Status { get; set;}
        public DateOnly? StartDate {get; set;}
        public DateOnly? DueDate {get; set;}
        // public DateTime? CreatedAt {get; set;}
        // public DateTime? UpdatedAt {get; set;}
}

public class MemoUpdateRequest
{
     public int? UserId { get; set;}
     public int Id { get; set;}
        public int? Seq { get; set;}
        public string? Title { get; set;}
        public string? Type { get; set;}
        public bool? Status { get; set;}
        public DateOnly? StartDate {get; set;}
        public DateOnly? DueDate {get; set;}
        // public DateTime? CreatedAt {get; set;}
        public DateTime UpdatedAt {get; set;}
}

public class DeleteMemoRequest
{
     public int? UserId { get; set;}
     public int Id { get; set;}
     public int Seq { get; set;}
     public string? Title {get; set;}
}