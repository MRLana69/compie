using SYBO.Components.Json;
using UnityEngine;

namespace SYBO.Components.JsonValidator
{
	public class DictionaryContents
	{
		[SerializeField]
		[Required]
		private float _myFloat;

		[Required]
		public MyFancyEnum PublicEnumAliasedAndInt;

		[EnumAsString]
		public MyFancyEnum AsString;
	}
}
