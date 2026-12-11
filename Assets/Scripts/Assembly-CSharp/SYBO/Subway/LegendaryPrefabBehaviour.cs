using UnityEngine;

namespace SYBO.Subway
{
	public class LegendaryPrefabBehaviour : MonoBehaviour
	{
		[SerializeField]
		private Animation[] _animations;

		[SerializeField]
		private ParticleSystem[] _particles;

		[SerializeField]
		private Transform[] _transforms;

		[SerializeField]
		private bool _disableWhileNotTriggered;

		private void Awake()
		{
		}

		public void Play()
		{
		}

		public void Stop()
		{
		}
	}
}
