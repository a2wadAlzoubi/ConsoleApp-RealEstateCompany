using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.DataAccess.Models
{
    public class Property : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public PropertyType Type { get; set; }
        public double Price { get; set; }
        public bool IsAvailable { get; set; } = true;
        public bool IsForRent { get; set; }
    }
}
