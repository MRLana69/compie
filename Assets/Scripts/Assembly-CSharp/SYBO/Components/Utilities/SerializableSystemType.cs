using System;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	[Serializable]
	public class SerializableSystemType : ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _assemblyQualifiedName;

		private Type _systemType;

		public Type SystemType
		{
			get
			{
				return null;
			}
			set
			{
			}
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
	}
}
