using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	public class CoinRenderer : MonoBehaviour
	{
		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private Glow _glow;

		private PickupRotate _pickupRotate;

		private Transform _transform;

		private bool _actualRendering;

		private bool _renderersEnabled;

		private void Awake()
		{
		}

		public void UpdateCoinRenderer(float time, float characterZ, bool lowPerformanceLevel)
		{
		}

		public void ToggleRenderers(bool enabled)
		{
		}
	}
}
