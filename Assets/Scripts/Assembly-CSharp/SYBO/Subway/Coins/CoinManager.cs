using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	public class CoinManager : SingletonMonoBehaviour<CoinManager>
	{
		[SerializeField]
		private GameObject _coinPrefab;

		private HashSet<Coin> _activeCoins;

		private List<Coin> _coinsCopy;

		private GameStats _gameStats;

		private Character _character;

		[CompilerGenerated]
		private EventHandler m_OnCoinCollected;

		public event EventHandler OnCoinCollected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected void Start()
		{
		}

		public bool IsSpawned(Coin coin)
		{
			return false;
		}

		public void NotifyCoinActivated(Coin coin)
		{
		}

		public void NotifyCoinDeactivated(Coin coin)
		{
		}

		public void NotifyCoinDestroyed(Coin coin)
		{
		}

		public Coin SpawnCoin(Vector3 position, Transform parentTransform = null)
		{
			return null;
		}

		private void RewardCoin()
		{
		}

		private void Update()
		{
		}

		public void PickupCoin(Coin coin)
		{
		}

		private void RaiseOnCoinCollected()
		{
		}

		public void ResetCoins()
		{
		}
	}
}
