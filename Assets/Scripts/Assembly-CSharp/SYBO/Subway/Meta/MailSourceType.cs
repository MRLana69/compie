using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[DataContract]
	public enum MailSourceType
	{
		Local = 0,
		Remote = 1
	}
}
