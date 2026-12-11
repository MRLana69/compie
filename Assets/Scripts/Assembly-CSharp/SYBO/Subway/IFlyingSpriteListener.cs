using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public interface IFlyingSpriteListener
	{
		GameObject gameObject { get; }

		List<FlyingSpriteIdentifierAndDestination> GetAllDestinations();

		bool InterestedInFlyingSpriteIdentifier(RewardItemData reward);

		void HandleOperationAdded(FlyingSpriteOperation operation);

		Transform GetDestination(RewardItemData reward);
	}
}
