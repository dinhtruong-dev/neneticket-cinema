using neneticket_backend.Repositories.Implementations;
using neneticket_backend.Repositories.Interfaces;
using neneticket_backend.Services;
using neneticket_backend.Services.Interfaces;
using neneticket_backend.Services.Implementations;

namespace neneticket_backend.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IMovieRepository, MovieRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IShowtimeRepository, ShowtimeRepository>();
            services.AddScoped<ICinemaRepository, CinemaRepository>();
            services.AddScoped<ICinemaBranchRepository, CinemaBranchRepository>(); 
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();


            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IShowtimeService, ShowtimeService>();
            services.AddScoped<ICinemaService, CinemaService>();
            services.AddScoped<ICinemaBranchService, CinemaBranchService>();
            services.AddScoped<IBookingService, BookingService>();
            services.AddScoped<IPayOSService, PayOSService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ITicketService, TicketService>();

            return services;
        }
    }
}