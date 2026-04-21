
using System.Collections.Generic;

namespace Udemy.TennisApp.IResponse
{
	public class Response:IResponse
	{
		public Response(ResponseType responseType) 
		{
			ResponseType = responseType;
		}
		public Response(ResponseType responseType, string message)
		{
			Message= message;
			ResponseType = responseType;
		}
        public Response(ResponseType responseType, List<CustomValidationError> errors)
        {
            ValidationErrors = errors;
        }

        public string Message { get; set; }
		public ResponseType ResponseType { get; set; }
        public List<CustomValidationError> ValidationErrors { get; set; }
    }
	public enum ResponseType
	{
		Success,
		ValidationError,
		NotFound,
		Error
	}
}
