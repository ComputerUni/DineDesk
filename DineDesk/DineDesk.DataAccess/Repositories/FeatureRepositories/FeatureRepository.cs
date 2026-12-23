using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.FeatureRepositories;

public class FeatureRepository(DineDeskContext context) : GenericRepository<Feature>(context), IFeatureRepository
{
}
