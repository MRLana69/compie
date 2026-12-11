using System;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class MailRequest
	{
		public string ID;

		public static implicit operator MailRequest(Mail mail)
		{
			return null;
		}
	}
}
