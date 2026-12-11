using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class RunStateSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private GameObject _stateMachinePrefab;

		public override void Initialize()
		{
		}
	}
}
