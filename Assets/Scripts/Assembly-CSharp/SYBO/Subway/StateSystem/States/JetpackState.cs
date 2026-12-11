using System.Collections;
using System.Collections.Generic;
using Info;
using SYBO.Common.StateSystem;
using SYBO.Subway.Coins;
using SYBO.Subway.StateSystem.States.Settings;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public class JetpackState : FlyingState
	{
		private const float CoinStayInTrackDistance = 60f;

		private const float CoinSpacingInZ = 30f;

		private JetpackStateSettings _settings;

		private List<Coin> _dynamicSpawnedCoins;

		protected override UpgradeType UpgradeType => UpgradeType._notset;

		public JetpackState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void Leave(State toState)
		{
		}

		private void SpawnCoins(float startZ, float endZ, float height)
		{
		}

		private IEnumerator SpawnCoinCurve(AnimationCurve curve, float startZ, float endZ, float height)
		{
			return null;
		}

		private void DespawnCoins()
		{
		}

		protected override float GetFlyingSpeed()
		{
			return 0f;
		}
	}
}
