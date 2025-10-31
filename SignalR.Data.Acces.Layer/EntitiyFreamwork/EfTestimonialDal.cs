using SignalR.Data.Acces.Layer.Abstract;
using SignalR.Data.Acces.Layer.Concrete;
using SignalR.Data.Acces.Layer.Repositories;
using SignalR.Entitiy.Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.Data.Acces.Layer.EntitiyFreamwork
{
    public class EfTestimonialDal(SignalRDbContext context):GenericRepository<Testimonial>(context), ITestimonial
    {

    }
}
