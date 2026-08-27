using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Core.Extentions.Exception
{
    public class ErrorDetails
    {
        //hata bilgileri 
        public string Message { get; set; }
        public int StatausCode { get; set; }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this); //Hataları json formatında göstericek 
        }
        /*
         meesage : "djasmvfd"
        statuscode: 3510
         */
    }
}
