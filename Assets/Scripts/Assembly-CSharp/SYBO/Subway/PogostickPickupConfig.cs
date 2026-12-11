using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class PogostickPickupConfig : ScriptableObject
	{
		[SerializeField]
		private float _jumpHeight;

		[SerializeField]
		private float _jumpDistance;

		[SerializeField]
		private AnimationCurve _jumpHeightCurve;

		[SerializeField]
		private float _jumpApexTime;

		[SerializeField]
		private PogostickCoinSpawner _coinSpawner;

		[SerializeField]
		private float _coinDespawnOffset;

		public float JumpHeight => 0f;

		public AnimationCurve JumpHeightCurve => null;

		public float JumpApexTime => 0f;

		public float JumpDistance => 0f;

		public PogostickCoinSpawner CoinSpawner => null;

		public float CoinDespawnOffset => 0f;
	}
}
