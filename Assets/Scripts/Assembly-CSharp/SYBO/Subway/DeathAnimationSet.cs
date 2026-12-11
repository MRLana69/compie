using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class DeathAnimationSet : ScriptableObject
	{
		[SerializeField]
		private string _trigger;

		[SerializeField]
		private float _catchupTime;

		public string Trigger => null;

		public float CatchupTime => 0f;
	}
}
