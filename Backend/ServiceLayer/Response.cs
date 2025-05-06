using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Generic envelope returned by every service‑layer method, following the project specification:
    /// <code>{ "ErrorMessage": string?, "ReturnValue": T? }</code>
    /// When <see cref="ErrorMessage"/> is <c>null</c>, the call succeeded and <see cref="ReturnValue"/>
    /// holds the result (which may itself be <c>null</c> for <c>void</c> operations).
    /// </summary>
    /// <typeparam name="T">Type of the successful return value.</typeparam>
    public class Response<T>
    {
        /// <summary>
        /// A non‑null value indicates that the operation failed and contains a human‑readable explanation.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// The payload produced by a successful call. Undefined (null) when <see cref="ErrorMessage"/> is set.
        /// </summary>
        public T? ReturnValue { get; set; }

        /// <summary>
        /// Creates an <em>empty</em> successful response (no error, no return value).
        /// </summary>
        public Response() { }

        /// <summary>
        /// Creates a failed response with an error message.
        /// </summary>
        /// <param name="errorMessage">Description of the failure.</param>
        public Response(string ErrorMessage) { 
            this.ErrorMessage = ErrorMessage;
        }

        /// <summary>
        /// Creates a response that contains both an error message and a value
        /// (rarely used, but allowed by the spec).
        /// </summary>
        /// <param name="errorMessage">Description of the failure.</param>
        /// <param name="returnValue">Value produced despite the error.</param>
        public Response(string ErrorMessage, T ReturnValue) 
        {
            this.ErrorMessage = ErrorMessage;
            this.ReturnValue = ReturnValue;
        }

        /// <summary>
        /// Creates a successful response that wraps a non‑null value.
        /// </summary>
        /// <param name="returnValue">Returned object.</param>
        public Response(T ReturnValue) 
        {
            this.ReturnValue = ReturnValue;
        }
    }
}
