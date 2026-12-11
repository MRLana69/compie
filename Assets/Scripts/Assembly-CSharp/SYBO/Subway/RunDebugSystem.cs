using System;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class RunDebugSystem : ScriptableObjectSystem
	{
		[Serializable]
		public class InputEventWrapper
		{
			public KeyCode KeyCode;

			public EventChannel Event;

			public SpawnID SpawnID;
		}

		public void UpdateRun()
		{
		}
	}
}
