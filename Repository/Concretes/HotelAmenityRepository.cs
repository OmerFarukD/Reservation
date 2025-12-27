using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class HotelAmenityRepository : EfRepositoryBase<HotelAmenity, AppDbContext>, IHotelAmenityRepository
{
    public HotelAmenityRepository(AppDbContext context) : base(context)
    {
    }
}