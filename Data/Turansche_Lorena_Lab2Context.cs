using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Turansche_Lorena_Lab2.Models;

namespace Turansche_Lorena_Lab2.Data
{
    public class Turansche_Lorena_Lab2Context : DbContext
    {
        public Turansche_Lorena_Lab2Context (DbContextOptions<Turansche_Lorena_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Turansche_Lorena_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Turansche_Lorena_Lab2.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Turansche_Lorena_Lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Turansche_Lorena_Lab2.Models.Author> Authors { get; set; } = default!;
        public DbSet<Turansche_Lorena_Lab2.Models.Order> Order { get; set; } = default!;
    }
}
