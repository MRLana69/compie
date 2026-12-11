using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Json
{
	public class JsonContext
	{
		public class SubtreeFileReference
		{
			public string Filename;

			public object SubObject;

			public JsonFieldInfo Field;
		}

		private class SerializeByKeyReferenceData
		{
			public JsonFieldInfo field;

			public object json;

			public SerializeByKeyReferenceData next;
		}

		private class DeserializeByKeyReferenceData
		{
			public object obj;

			public JsonFieldInfo field;

			public object json;

			public DeserializeByKeyReferenceData next;
		}

		private class SerializationCallback
		{
			public ISerializationCallbackReceiver serializedInterface;

			public SerializationCallback next;
		}

		public const int MaximumNestingDepth = 100;

		public JsonObjectStore ObjectStore;

		public JsonCustomSerializerCollection CustomSerializers;

		public bool TolerateBlindReferencesOnSerialize;

		public bool RemoveWhitespace;

		public bool IncludeStatics;

		public Predicate<JsonFieldInfo> ShouldFilterField;

		public List<SubtreeFileReference> JsonFileReferences;

		private int nestedDeserializeCounter;

		private int nestedSerializeCounter;

		private DeserializeByKeyReferenceData _referenceDataToBeResolved;

		private SerializeByKeyReferenceData _referenceDataToBeValidated;

		private SerializationCallback _lastSerializationCallback;

		private SerializationCallback _firstSerializationCallback;

		public object Serialize<T>(T data)
		{
			return null;
		}

		public T Deserialize<T>(object json)
		{
			return default;
		}

		public void BeginDeserialize()
		{
		}

		public void EndDeserialize()
		{
		}

		public void BeginSerialize()
		{
		}

		public void EndSerialize()
		{
		}

		public void RegisterSerializeByKeyReference(JsonFieldInfo field, object json)
		{
		}

		public void RegisterDeserializeByKeyReference(object obj, JsonFieldInfo field, object json)
		{
		}

		public void RegisterSerializationCallBack(ISerializationCallbackReceiver serializedInterface)
		{
		}

		public JsonContext Duplicate()
		{
			return null;
		}

		public Dictionary<Type, HashSet<string>> CollectUnknownReferences()
		{
			return null;
		}

		public void ResolveKnownReferences()
		{
		}

		private void ResolveReferences()
		{
		}

		private void InvokeSerializationEvents()
		{
		}

		private void ValidateReferences()
		{
		}
	}
}
