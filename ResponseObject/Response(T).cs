using System.Collections.Generic;

namespace Udemy.TennisApp.IResponse
{
    public class Response<T> : Response, IResponse<T>
    {
        public T Data { get; set; }
        public Response(ResponseType responseType, T data) : base(responseType)
        {
            Data = data;
        }
        public Response(ResponseType responseType,string message) : base(responseType,message)
        {
        }
        public Response(ResponseType responseType, T data, string message) : base(responseType, message)
        {
            Data = data;
        }
        public Response(ResponseType responseType,T data,List<CustomValidationError> errors) : base(responseType)
        {
            ValidationErrors = errors;
            Data = data;
        }
        public List<CustomValidationError> ValidationErrors { get; set; }

    }
}
