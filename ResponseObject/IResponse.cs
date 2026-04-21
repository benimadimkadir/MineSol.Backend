using System.Collections.Generic;

namespace Udemy.TennisApp.IResponse
{
	public interface IResponse
	{
		string Message { get; set; }
		ResponseType ResponseType { get; set; }
        List<CustomValidationError> ValidationErrors { get; set; }
    }
}
