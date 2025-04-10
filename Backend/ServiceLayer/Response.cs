using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class Response<T>
    {
        public string? errorMsg;
        public T? returnVal;

        public Response() { }

        public Response(string errormsg) { 
            this.errorMsg = errormsg;
        }
        public Response(string errormsg, T returnVal) 
        {
           this.errorMsg = errormsg;

        }
        public Response(T returnVal) 
        {
            this.returnVal = returnVal;
        }
    }
}
