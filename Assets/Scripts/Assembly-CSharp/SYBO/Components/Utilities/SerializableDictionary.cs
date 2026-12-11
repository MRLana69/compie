using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		private readonly string ErrorMsgFormat;

		[SerializeField]
		private List<TKey> _keys;

		[SerializeField]
		private List<TValue> _values;

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
