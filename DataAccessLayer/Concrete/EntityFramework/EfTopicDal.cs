using Core.DataAccess;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.Content;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Concrete.EntityFramework
{
    public class EfTopicDal: EfEntityRepository<Topic,SocialMediaContext>,ITopicDal
    {
    }
}
