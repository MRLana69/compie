using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class RollImpactColorControl : MonoBehaviour
	{
		[SerializeField]
		private Renderer _rollImpactRockRenderer;

		[SerializeField]
		private ParticleSystem _rollImpactDustParticles;

		private void Start()
		{
		}
	}
}
