using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Concretes;
using Repository.Contexts;

namespace Repository;

public static class RepositoryServiceExtensions
{
    public static IServiceCollection AddRepositoryServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("SqlCon")));
        
        services.AddScoped<IUnitOfWork<AppDbContext>, UnitOfWork<AppDbContext>>();
        
        
        
        services.AddScoped<IHotelRepository, HotelRepository>();
        services.AddScoped<IRoomTypeRepository, RoomTypeRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IGuestRepository, GuestRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReservationRoomRepository, ReservationRoomRepository>();
        services.AddScoped<IRoomGuestRepository, RoomGuestRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<ISeasonalPriceRepository, SeasonalPriceRepository>();
        services.AddScoped<IAmenityRepository, AmenityRepository>();
        services.AddScoped<IHotelAmenityRepository, HotelAmenityRepository>();
        services.AddScoped<IRoomTypeAmenityRepository, RoomTypeAmenityRepository>();
        services.AddScoped<IHotelImageRepository, HotelImageRepository>();
        services.AddScoped<IRoomTypeImageRepository, RoomTypeImageRepository>();
        services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();


        return services;
    }
}