namespace JWTAuthenticationWebAPI.DBModel;

public class User
{
    public Guid UserID { get; set; }
    public string? PersonName { get; set; }
    public string? Email {  get; set; }
    public string? Password { get; set; }
    public string? Gender { get; set; }
}
