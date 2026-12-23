using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.SocialMediaRepositories;

public class SocialMediaRepository(DineDeskContext context) : GenericRepository<SocialMedia>(context), ISocialMediaRepository
{
}
