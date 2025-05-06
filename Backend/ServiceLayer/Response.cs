using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class Response<T>
    {
        public string? ErrorMessage { get; set; }
        public T? ReturnValue { get; set; }

        public Response() { }
        
        public Response(string ErrorMessage) { 
            this.ErrorMessage = ErrorMessage;
        }
        public Response(string ErrorMessage, T ReturnValue) 
        {
            this.ErrorMessage = ErrorMessage;
            this.ReturnValue = ReturnValue;
        }
        public Response(T ReturnValue) 
        {
            this.ReturnValue = ReturnValue;
        }
    }
}
