using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class MailBoxData
	{
		[Required]
		public Dictionary<string, MailBoxEntry> Entries;
	}
}
