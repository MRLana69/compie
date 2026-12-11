using System;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	public static class GameObjectUtil
	{
		public static T GetOrAddComponent<T>(GameObject target) where T : Component
		{
			return null;
		}

		public static T GetOrAddComponent<T>(GameObject target, bool willForceHideInInspector) where T : Component
		{
			return null;
		}

		public static Component GetOrAddComponent(Type type, GameObject target, bool willForceHideInInspector)
		{
			return null;
		}
	}
}
