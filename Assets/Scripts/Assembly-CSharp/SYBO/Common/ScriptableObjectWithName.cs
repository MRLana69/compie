using UnityEngine;

namespace SYBO.Common
{
	public class ScriptableObjectWithName : ScriptableObject
	{
		private string _cacheName;

		public string CachedName => null;

		public override bool Equals(object other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(ScriptableObjectWithName lhs, ScriptableObjectWithName rhs)
		{
			return false;
		}

		public static bool operator !=(ScriptableObjectWithName lhs, ScriptableObjectWithName rhs)
		{
			return false;
		}
	}
}
