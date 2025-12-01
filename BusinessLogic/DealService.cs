using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstate.DataAccess.Models;
using RealEstate.DataAccess.Repositories;

namespace RealEstate.BusinessLogic.Services
{
    public interface IDealService
    {
        void Register(Deal deal);
        event Action<Deal> DealCompleted;
        IEnumerable<Deal> GetAll();
        IEnumerable<Deal> GetByClient(int clientId);
    }

    public class DealService : IDealService
    {
        private readonly IRepository<Deal> _dealRepo;
        private readonly IRepository<Property> _propRepo;

        public event Action<Deal> DealCompleted;

        public DealService(IRepository<Deal> dealRepo,
                           IRepository<Property> propRepo)
        {
            _dealRepo = dealRepo;
            _propRepo = propRepo;
        }

        public void Register(Deal deal)
        {
            var property = _propRepo.GetById(deal.PropertyId);
            if (property == null || !property.IsAvailable)
                throw new InvalidOperationException("Property is not available.");

            // mark property unavailable
            property.IsAvailable = false;
            _propRepo.Update(property);

            // record the deal
            deal.Date = DateTime.Now;
            deal.IsOpen = true;
            _dealRepo.Add(deal);

            // fire the delegate event
            DealCompleted?.Invoke(deal);
        }

        public IEnumerable<Deal> GetAll() => _dealRepo.GetAll();

        public IEnumerable<Deal> GetByClient(int clientId)
        {
            return _dealRepo.GetAll()
                            .Where(d => d.ClientId == clientId);
        }
    }
}
