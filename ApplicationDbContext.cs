using Microsoft.EntityFrameworkCore;

namespace BepVietWeb.Data

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}