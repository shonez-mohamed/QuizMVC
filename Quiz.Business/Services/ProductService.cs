using Quiz.Data.Models;
using Quiz.Data.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IGenaricRepository<Product> _repo;
        public ProductService(IGenaricRepository<Product> repo)
        {
            _repo = repo;
        }
        public IEnumerable<Product> GetAll()
        {
            return _repo.GetAll();
        }
        public Product? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public void Create(Product product)
        {
            _repo.Add(product);
            _repo.SaveChanges();
        }
        public void Update(Product product)
        {
            _repo.Update(product);
            _repo.SaveChanges();
        }
        public void Delete(int id)
        {
            var product = _repo.GetById(id);
             _repo.Delete(product);
             _repo.SaveChanges();

        }

     
     
     
    }
}
