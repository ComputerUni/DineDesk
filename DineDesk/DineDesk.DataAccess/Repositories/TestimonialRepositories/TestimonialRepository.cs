using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.TestimonialRepositories;

public class TestimonialRepository(DineDeskContext context) : GenericRepository<Testimonial>(context), ITestimonialRepository
{
}
