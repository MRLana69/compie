using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	[CreateAssetMenu]
	public class PropertyType : ScriptableObject
	{
		public enum ValueType
		{
			Float = 0
		}

		public ValueType Type;
	}
}
