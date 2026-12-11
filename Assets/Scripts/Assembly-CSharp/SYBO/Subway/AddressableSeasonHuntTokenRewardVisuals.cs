using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class AddressableSeasonHuntTokenRewardVisuals : AddressableRewardVisuals
	{
		private const string MenuItem = "AddressableSeasonHuntTokenRewardVisuals";

		[SerializeField]
		private AddressableSeasonHuntTokenVisualSet _itemVisualSet;

		public override AddressableItemVisualSet VisualSet => null;
	}
}
