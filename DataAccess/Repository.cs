using System;
using System.Collections.Generic;
using System.Linq;
using RealEstate.DataAccess.Models;

namespace RealEstate.DataAccess.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        T GetById(int id);
        IEnumerable<T> GetAll();
    }


    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly List<T> _storage;
        public Repository(List<T> storage) => _storage = storage;

        public void Add(T entity)
        {
            int newId = _storage.Count == 0 ? 1 : _storage.Max(e => e.Id) + 1;
            entity.Id = newId;
            _storage.Add(entity);
        }

        public void Update(T entity)
        {
            var existing = GetById(entity.Id);
            if (existing == null) return;
            _storage.Remove(existing);
            _storage.Add(entity);
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null) _storage.Remove(existing);
        }

        public T GetById(int id) => _storage.FirstOrDefault(e => e.Id == id);
        public IEnumerable<T> GetAll() => _storage;
    }











}