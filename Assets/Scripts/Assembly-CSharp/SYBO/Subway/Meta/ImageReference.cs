using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[DataContract]
	public class ImageReference
	{
		[DataMember]
		public string URL;

		[DataMember]
		public string Key;

		[DataMember]
		public int Width;

		[DataMember]
		public int Height;

		public ImageReference Clone()
		{
			return null;
		}
	}
}
