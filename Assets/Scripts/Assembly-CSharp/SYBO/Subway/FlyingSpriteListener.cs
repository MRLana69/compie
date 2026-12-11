using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class FlyingSpriteListener : MonoBehaviour, IFlyingSpriteListener
	{
		[SerializeField]
		private List<FlyingSpriteIdentifierAndDestination> _spritesAndDestinations;

		GameObject IFlyingSpriteListener.gameObject => null;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public List<FlyingSpriteIdentifierAndDestination> GetAllDestinations()
		{
			return null;
		}

		private CurrencyCounter CounterForCurrency(RewardItemData reward)
		{
			return null;
		}

		public bool InterestedInFlyingSpriteIdentifier(RewardItemData reward)
		{
			return false;
		}

		public Transform GetDestination(RewardItemData reward)
		{
			return null;
		}

		public virtual void HandleOperationAdded(FlyingSpriteOperation operation)
		{
		}

		public virtual void HandleOperationCompleted(FlyingSpriteOperation operation)
		{
		}

		public void HandleSpriteSpawned(FlyingSpriteOperation operation)
		{
		}

		public void HandleSpriteDespawned(FlyingSpriteOperation operation)
		{
		}
	}
}
