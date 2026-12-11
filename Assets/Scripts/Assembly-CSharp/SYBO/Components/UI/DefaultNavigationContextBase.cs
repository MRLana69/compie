using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	[Serializable]
	public abstract class DefaultNavigationContextBase : ScriptableObject
	{
		public abstract StateInfo GetStateInfo();
	}
}
