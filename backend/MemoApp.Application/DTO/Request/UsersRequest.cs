public class CreateUsers
{
    public string? Username { get ; set ; }
    public string? Name { get ; set ; }
    public string? Password { get ; set ; }
    public string? UserRole { get ; set ; }
    // public DateTime? CreatedAt { get ; set ; }
    // public DateTime? UpdatedAt { get ; set ; }
}

public class UpdateUsers
{
    public string Username { get ; set ; }
    public string? Name { get ; set ; }
    public string? Password { get ; set ; }
    public string? UserRole { get ; set ; }
    // public DateTime? UpdatedAt { get ; set ; }
}

public class DeleteUsers
{
    // public Guid Id {get; set;}
    public string? Username { get ; set ; }
    // public string? Name { get ; set ; }
    // public string? Password { get ; set ; }
    // public string? UserRole { get ; set ; }
    // public string? CreatedAt { get ; set ; }
    // public string? UpdatedAt { get ; set ; }
}