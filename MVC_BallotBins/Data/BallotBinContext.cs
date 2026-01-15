using Microsoft.EntityFrameworkCore;
using MVC_BallotBins.Models;

namespace MVC_BallotBins.Data
{
    public class BallotBinContext : DbContext
    {
        public BallotBinContext(DbContextOptions<BallotBinContext> options) : base(options) { }

        public DbSet<TableUser> Users { get; set; }
        public DbSet<TableAfvaldetectie> Afvaldetecties { get; set; }
    }
}
