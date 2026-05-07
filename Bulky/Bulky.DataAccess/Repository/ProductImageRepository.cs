

using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using BulkyWeb.DataAccess.Data;

namespace Bulky.DataAccess.Repository
{
    public class ProductImageRepository :Repository<ProductImage> ,IProductImageRepository
    {
        private ApplicationDbContext _db;
        public ProductImageRepository(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }
       

        public void Update(ProductImage obj)
        {
            _db.ProductImages.Update(obj);
        }
    }
}
