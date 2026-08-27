using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class UserImage : IEntity
    {
        //kullanıcıların görsellerini ayrı bir veritabanında tutmak için oluşturdum. 
        public int id { get; set; }
        public int userId { get; set; }
        public string ImagePath { get; set; }
        public DateTime Date { get; set; }

    }
}
