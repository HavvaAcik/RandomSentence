using Microsoft.EntityFrameworkCore;
using RandomSentence.Models;
using System.Collections.Generic;
using Action = RandomSentence.Models.Action;

namespace RandomSentence.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Action> Actions { get; set; }
        public DbSet<ObjectItem> ObjectItems { get; set; }
        public DbSet<Place> Places { get; set; }
    }
}
