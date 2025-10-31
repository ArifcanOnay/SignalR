using SignalR.Businnes.Layer.Abstract;
using SignalR.Data.Acces.Layer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.Businnes.Layer.Services
{
    public class GenericManager<T> : IGenericService<T> where T : class
    {
        private readonly IGenericDal<T> _genericDal;

        public GenericManager(IGenericDal<T> genericDal)
        {
            _genericDal = genericDal;
        }

        public void TAdd(T entity)
        {
            _genericDal.AddEntity(entity);
        }

        public void TDelete(T entity)
        {
            _genericDal.Delete(entity);
        }

        public List<T> TGetAll()
        {
            return _genericDal.GetAll();   
        }

        public T TGetById(int id)
        {
            return _genericDal.GetById(id);
        }

        public void TUpdate(T entity)
        {
            _genericDal.Update(entity);
        }
    }
}
