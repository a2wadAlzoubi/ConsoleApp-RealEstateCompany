using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstate.DataAccess.Models;
using RealEstate.DataAccess.Repositories;

namespace RealEstate.BusinessLogic.Services
{
    // ---- User Service ----
    public interface IUserService
    {
        User Register(string username, string password, UserRole role);
        User Login(string username, string password);
        IEnumerable<User> GetAllEmployees();
        IEnumerable<User> GetAllClients();
        void DeleteEmployee(int id);
        void DeleteClient(int id);
    }

    public class UserService : IUserService
    {
        private readonly IRepository<User> _repo;
        public UserService(IRepository<User> repo) => _repo = repo;

        public User Register(string username, string password, UserRole role)
        {
            if (_repo.GetAll()
                     .Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Username already exists.");
            }

            var user = new User { Username = username, Password = password, Role = role };
            _repo.Add(user);
            return user;
        }

        public User Login(string username, string password)
        {
            return _repo.GetAll()
                        .FirstOrDefault(u =>
                            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)
                            && u.Password == password);
        }

        public IEnumerable<User> GetAllEmployees()
        {
            return _repo.GetAll().Where(u => u.Role == UserRole.Employee);
        }

        public IEnumerable<User> GetAllClients()
        {
            return _repo.GetAll().Where(u => u.Role == UserRole.Client);
        }

        public void DeleteEmployee(int id) => _repo.Delete(id);
        public void DeleteClient(int id) => _repo.Delete(id);
    }
}