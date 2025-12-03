using JWTAuthenticationWebAPI.DBModel;
using Microsoft.EntityFrameworkCore;
namespace JWTAuthenticationWebAPI.DBContext;

public class MyDBContext: DbContext
{
    public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
    {

    }
    public DbSet<User> Users { get; set; }
}
