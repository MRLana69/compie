using System;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	[Serializable]
	public class SerializableSystemType : ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _typeName;

		[SerializeField]
		private string _typeFullName;

		[SerializeField]
		private string _assemblyHint;

		public Type SystemType { get; set; }

		public string ShortTypeName => null;

		public string FullTypeName => null;

		public string SourceAssembly => null;

		public SerializableSystemType(string shortName, string fullName, string assemblyHint)
		{
		}

		public SerializableSystemType(Type systemType)
		{
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(SerializableSystemType otherSystemType)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public static bool operator ==(SerializableSystemType a, SerializableSystemType b)
		{
			return false;
		}

		public static bool operator !=(SerializableSystemType a, SerializableSystemType b)
		{
			return false;
		}

		public static implicit operator Type(SerializableSystemType serialized)
		{
			return null;
		}
	}
}
