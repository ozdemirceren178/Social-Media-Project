using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.IoC
{
    public class ServiceTool
    {
        public static IServiceProvider serviceProvider { get; set; }
        //IServiceProvider : uygulamanın ihtiyacı olan servisleri oluşturmak ve yönetmek için kullanılır
        public static IServiceCollection Create(IServiceCollection services)
        {
            //bu koleksiyonu kullanarak  
            //BuildServiceProvider() özelliğine atılır 
            serviceProvider = services.BuildServiceProvider();// dışarı atıldı 
            return services;
        }


    }
}
