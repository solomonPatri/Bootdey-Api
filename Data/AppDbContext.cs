using bootdey_api;
using Microsoft.EntityFrameworkCore;
using bootdey_api.Notes.Model;
using bootdey_api.Users.Model;
using bootdey_api.Categories.Model;

namespace bootdey_api.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {



        }

        public virtual DbSet<Note> Notes
        {

            get;set;



        }
        public virtual DbSet<User> Users
        {
            get;set;


        }
        public virtual DbSet<Category> Categories
        {

            get; set;



        }













    }
}
