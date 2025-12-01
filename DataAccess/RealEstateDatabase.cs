using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.DataAccess.Models
{
    public class RealEstateDatabase
    {
        public List<Property> Properties { get; } = new();
        public List<Deal> Deals { get; } = new();
        public List<User> Users { get; } = new();
    }
}
