using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.IoC
{
    public interface ICoreModule
    {
        //IOC prensibi yazılım süreçelrinde daha esnek bir kod hedefler. Bir bileşenin kontrolünü bir frameworrk veya ile ifade eder .
        //IOC : bağımlılığı en aza indirir. Bir bileşenin kendi bağımlılıkalrını dıaşrıdanenjekte edilmesine izin verir. =>DAHA ESNEK OLUR 
        //esnekleştirir. Dependency injection ile 

        void Load(IServiceCollection serviceCollection);// modülleri servisleri bağımlılık yapılanmasını düzenleyecek
         //yani   IServiceCollection  düzenleyeek.
         //



    }
}
