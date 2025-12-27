using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class HotelImageRepository : EfRepositoryBase<HotelImage, AppDbContext>, IHotelImageRepository
{
    public HotelImageRepository(AppDbContext context) : base(context)
    {
    }
}