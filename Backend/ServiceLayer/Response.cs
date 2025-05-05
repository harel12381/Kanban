using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class Response<T>
    {
        public string? errorMsg { get; set; }
        public T? returnVal { get; set; }

        public Response() { }
        
        public Response(string errorMsg) { 
            this.errorMsg = errorMsg;
        }
        public Response(string errorMsg, T returnVal) 
        {
            this.errorMsg = errorMsg;
            this.returnVal = returnVal;
        }
        public Response(T returnVal) 
        {
            this.returnVal = returnVal;
        }
    }
}
