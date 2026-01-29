using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
           
        
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<BookBorrow> BooksBorrow { get; set; }
        public DbSet<BookImportance> BooksImportance { get; set; }
        public DbSet<BookList> BooksList { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Penality> Penalities { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentPenality> StudentsPenality { get; set; }

    }
}
