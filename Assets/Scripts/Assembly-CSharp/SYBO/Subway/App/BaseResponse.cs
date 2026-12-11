using System;

namespace SYBO.Subway.App
{
	public class BaseResponse : RestResponse
	{
		public DateTime ts;

		public string error;

		public int kind;
	}
}
