using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[DataContract]
	public enum MailReadStrategy
	{
		DeleteAfterRead = 0,
		KeepUntilExpired = 1,
		KeepAfterRead = 2
	}
}
