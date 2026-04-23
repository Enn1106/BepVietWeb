using BepVietWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BepVietWeb.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
public DbSet<MonAn> MonAns { get; set; }    
public DbSet<DanhMuc> DanhMucs { get; set; }

}
