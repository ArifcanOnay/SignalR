using Microsoft.EntityFrameworkCore;
using SignalR.Data.Acces.Layer.Abstract;
using SignalR.Data.Acces.Layer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.Data.Acces.Layer.Repositories
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        private readonly SignalRDbContext _context;
       
        public GenericRepository(SignalRDbContext Context)
        {
            _context = Context;
           
        }
        public void AddEntity(T entity)
        {
            _context.Set<T>().Add(entity);  
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();


        }

        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public void Update(T entity)
        {
           _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }
    }
}
