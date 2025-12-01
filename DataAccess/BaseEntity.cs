using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.DataAccess.Models
{
    public enum PropertyType { Apartment, Villa, Office, Shop, Land }
    public enum DealType { Purchase, Rent }
    public enum UserRole { Admin, Employee, Client }


    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }
}
