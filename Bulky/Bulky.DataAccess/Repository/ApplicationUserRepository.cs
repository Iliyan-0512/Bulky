
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using BulkyWeb.DataAccess.Data;

namespace Bulky.DataAccess.Repository
{
    public class ApplicationUserRepository :Repository<ApplicationUser> ,IApplicationUserRepository
    {
        private ApplicationDbContext _db;
        public ApplicationUserRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }
        public void Update(ApplicationUser applicationUser)
        {
            _db.Users.Update(applicationUser);
        }



    }
}
