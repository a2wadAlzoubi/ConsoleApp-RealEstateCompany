using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.DataAccess.Models
{
    public class Deal : BaseEntity
    {
        public int PropertyId { get; set; }
        public int ClientId { get; set; }
        public DealType Type { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public bool IsOpen { get; set; } = true;
    }
}
