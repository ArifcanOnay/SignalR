using SignalR.Businnes.Layer.Abstract;
using SignalR.Data.Acces.Layer.Abstract;
using SignalR.Entitiy.Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.Businnes.Layer.Services
{
    public class SocialMediaManager(IGenericDal<SocialMedia> genericDal) : GenericManager<SocialMedia>(genericDal), ISocialMediaService
    {
    }
}
