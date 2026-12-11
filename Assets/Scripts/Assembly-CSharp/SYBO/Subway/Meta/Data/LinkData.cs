using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LinkData
	{
		public string Singular;

		public string ViewAttribution;

		public string Android;

		public string IOS;

		public string Amazon;

		[Required]
		public string SchemaId;

		public string GetLink()
		{
			return null;
		}
	}
}
