using neneticket_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace neneticket_backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AccountRole> AccountRoles { get; set; }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MovieGenre> MovieGenres { get; set; }

        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<CinemaBranch> CinemaBranches { get; set; }

        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // MANY - MANY TABLES
            // =========================
            modelBuilder.Entity<AccountRole>()
                .ToTable("Account_Role")
                .HasKey(ar => new { ar.AccountId, ar.RoleId });

            modelBuilder.Entity<MovieGenre>()
                .ToTable("MovieGenres")
                .HasKey(mg => new { mg.MovieId, mg.GenreId });

            modelBuilder.Entity<AccountRole>()
                .HasOne(ar => ar.Account)
                .WithMany(a => a.AccountRoles)
                .HasForeignKey(ar => ar.AccountId);

            modelBuilder.Entity<AccountRole>()
                .HasOne(ar => ar.Role)
                .WithMany(r => r.AccountRoles)
                .HasForeignKey(ar => ar.RoleId);

            modelBuilder.Entity<MovieGenre>()
                .HasOne(mg => mg.Movie)
                .WithMany(m => m.MovieGenres)
                .HasForeignKey(mg => mg.MovieId);

            modelBuilder.Entity<MovieGenre>()
                .HasOne(mg => mg.Genre)
                .WithMany(g => g.MovieGenres)
                .HasForeignKey(mg => mg.GenreId);

            // =========================
            // DECIMAL CONFIG
            // =========================
            modelBuilder.Entity<Showtime>()
                .Property(p => p.BasePrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Booking>()
                .Property(p => p.TotalAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Ticket>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // =========================
            // REQUIRED FIELDS
            // =========================
            modelBuilder.Entity<Movie>()
                .Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(250);

            modelBuilder.Entity<Genre>()
                .Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Cinema>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Account>()
                .Property(a => a.UserName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Account>()
                .Property(a => a.Email)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Role>()
                .Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            // =========================
            // GLOBAL QUERY FILTERS
            // =========================
            modelBuilder.Entity<Movie>().HasQueryFilter(m => m.IsActive);
            modelBuilder.Entity<Cinema>().HasQueryFilter(c => c.IsActive);
            modelBuilder.Entity<Room>().HasQueryFilter(r => r.IsActive);
            modelBuilder.Entity<Showtime>().HasQueryFilter(s => s.IsActive);
            modelBuilder.Entity<Booking>().HasQueryFilter(b => b.IsActive);

           
            modelBuilder.Entity<Cinema>()
                .HasMany(c => c.Branches)
                .WithOne(b => b.Cinema)
                .HasForeignKey(b => b.CinemaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CinemaBranch>()
                .HasMany(b => b.Rooms)
                .WithOne(r => r.CinemaBranch)
                .HasForeignKey(r => r.CinemaBranchId)
                .OnDelete(DeleteBehavior.NoAction);

            

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Showtime)
                .WithMany(s => s.Tickets) 
                .HasForeignKey(t => t.ShowtimeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Booking)
                .WithMany(b => b.Tickets)
                .HasForeignKey(t => t.BookingId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Seat)
                .WithMany()
                .HasForeignKey(t => t.SeatId)
                .OnDelete(DeleteBehavior.NoAction);

           
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Showtime)
                .WithMany()
                .HasForeignKey(b => b.ShowtimeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}