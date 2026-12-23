using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.Entity.Entities;

namespace DineDesk.DataAccess.Repositories.ContactRepositories;

public class ContactRepository(DineDeskContext context) : GenericRepository<Contact>(context), IContactRepository
{
}
