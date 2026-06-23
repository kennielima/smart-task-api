namespace aspnet.Models;

public class User
{
    public int Id { get; set; }
    public int Name { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

}