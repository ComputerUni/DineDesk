using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.BookingRepositories;

public class BookingRepository(DineDeskContext context) : GenericRepository<Booking>(context), IBookingRepository
{
}
