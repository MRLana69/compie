using System;
using SYBO.Components.Json;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class IAPValidateRequest
	{
		[EnumAsString]
		public IAPProvider Provider;

		public string ProductId;

		public string Receipt;

		public string Type;
	}
}
