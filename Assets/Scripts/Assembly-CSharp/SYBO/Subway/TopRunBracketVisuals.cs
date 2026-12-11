using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	internal class TopRunBracketVisuals : ScriptableObject
	{
		[SerializeField]
		private TopRunBracketConfig[] _bracketConfigs;

		public TopRunBracketConfig FindBracketConfig(string bracketId)
		{
			return null;
		}
	}
}
