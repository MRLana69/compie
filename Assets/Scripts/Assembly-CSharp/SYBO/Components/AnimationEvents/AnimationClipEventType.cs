using System;
using SYBO.Components.Utilities.Scriptables;
using UnityEngine;

namespace SYBO.Components.AnimationEvents
{
	[Serializable]
	[ScriptablesSafeDelete]
	[ScriptablesUniqueName]
	[CreateAssetMenu]
	public class AnimationClipEventType : ScriptableObject
	{
		private const string Name = "AnimationClipEventType";
	}
}
