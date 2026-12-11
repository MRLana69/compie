using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class AnimatorTransitionTrigger : ScriptableObject
	{
		private const string Name = "AnimatorTransitionTrigger";

		[SerializeField]
		private string _trigger;

		public string Trigger => null;
	}
}
