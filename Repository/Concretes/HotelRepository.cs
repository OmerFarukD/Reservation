using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class HotelRepository : EfRepositoryBase<Hotel, AppDbContext>, IHotelRepository
{
    public HotelRepository(AppDbContext context) : base(context)
    {
    }
}