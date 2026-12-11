using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class AddProductToGroupData
	{
		[DataMember]
		[Required]
		public string ProductId;

		[DataMember]
		[Required]
		public string GroupId;

		public ProductData Product => null;

		public ProductGroupData Group => null;
	}
}
