public class Admin
{
    public int AdminId { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }   // <-- use this instead of HashedPassword
}
