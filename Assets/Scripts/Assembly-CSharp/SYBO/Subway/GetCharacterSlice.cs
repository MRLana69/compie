using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class GetCharacterSlice : BaseRewardSlice
	{
		[SerializeField]
		private MenuCharacter _characterModel;

		[SerializeField]
		private TextMeshProUGUI _outfitNameLabel;

		[SerializeField]
		private GameObject _seasonHuntTitle;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenImageLoader;

		[SerializeField]
		private float _tapToContinueTime;

		private CharacterOutfitIdentifier _displayedCharacter;

		private float _timer;

		private bool _isDefaultOutfit;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void Update()
		{
		}

		protected override void SetData(RewardSliceStateInfo stateInfo)
		{
		}

		private void OnCharacterLoaded()
		{
		}

		public void OnTapToContinue()
		{
		}
	}
}
