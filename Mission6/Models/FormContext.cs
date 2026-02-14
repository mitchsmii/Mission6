using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class FormContext : DbContext
{
    public FormContext(DbContextOptions<FormContext> options) : base(options)
    {
    }
    
    public DbSet<Form> Form { get; set; }
}