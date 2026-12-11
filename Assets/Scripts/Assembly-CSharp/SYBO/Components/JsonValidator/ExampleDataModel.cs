using System;
using System.Collections.Generic;
using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	[FailOnAdditionalProperties]
	[ValidatableData]
	public class ExampleDataModel
	{
		[NonSerialized]
		public string Title;

		public int Number;

		[Required]
		public SubModel CompositeDudeHolder;

		[JsonSerializeKeyOnly]
		public ReferencedClass DudeReference;

		public Dictionary<MyFancyEnum, DictionaryContents> NamedThings;
	}
}
