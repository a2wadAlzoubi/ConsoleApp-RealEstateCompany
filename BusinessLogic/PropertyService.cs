using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstate.DataAccess.Models;
using RealEstate.DataAccess.Repositories;

namespace RealEstate.BusinessLogic.Services
{
    public interface IPropertyService
    {
        Property Add(Property p);
        void Update(Property p);
        void Delete(int id);
        IEnumerable<Property> GetAll();
        IEnumerable<Property> Filter(Func<Property, bool> criteria);
    }

    public class PropertyService : IPropertyService
    {
        private readonly IRepository<Property> _repo;
        public PropertyService(IRepository<Property> repo) => _repo = repo;

        public Property Add(Property p)
        {
            _repo.Add(p);
            return p;
        }

        public void Update(Property p) => _repo.Update(p);
        public void Delete(int id) => _repo.Delete(id);
        public IEnumerable<Property> GetAll() => _repo.GetAll();

        public IEnumerable<Property> Filter(Func<Property, bool> criteria)
        {
            return _repo.GetAll().Where(criteria);
        }
    }
}
