using System;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Components.JsonValidator
{
	[CreateAssetMenu]
	public class ValidatedDataContainer : ScriptableObject
	{
		[Serializable]
		public class ValidatedData
		{
			public SerializableSystemType DataType;

			public string DataAssetName;
		}

		public ValidatedData[] DataSources;
	}
}
