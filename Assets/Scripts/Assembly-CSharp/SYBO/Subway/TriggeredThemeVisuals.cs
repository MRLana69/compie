using UnityEngine;

namespace SYBO.Subway
{
	public class TriggeredThemeVisuals : MonoBehaviour
	{
		[SerializeField]
		private Animation[] _animations;

		[SerializeField]
		private ParticleSystem[] _particles;

		private void Awake()
		{
		}

		public void Trigger()
		{
		}

		public void Untrigger()
		{
		}
	}
}
