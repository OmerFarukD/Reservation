using Models.Entities;
using Repository.Abstracts;
using Repository.Abstracts.Repositories;
using Repository.Contexts;

namespace Repository.Concretes;

public class AmenityRepository : EfRepositoryBase<Amenity,AppDbContext>, IAmenityRepository
{
    public AmenityRepository(AppDbContext context) : base(context)
    {
    }
}