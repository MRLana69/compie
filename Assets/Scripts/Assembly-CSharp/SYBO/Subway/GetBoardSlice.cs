using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class GetBoardSlice : BaseRewardSlice
	{
		[SerializeField]
		private MenuCharacter _characterModel;

		[SerializeField]
		private TextMeshProLocalized _localizedBoardName;

		[SerializeField]
		private Transform _rotatingTransform;

		[SerializeField]
		private Vector3[] _targetAngles;

		[SerializeField]
		private float _switchRotationTime;

		[SerializeField]
		private float _tapToContinueTime;

		private BoardUpgradeIdentifier _boardUpgradeId;

		private float _timer;

		private BoardVariationData _purchasedVariationData;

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

		private void HandleCharacterLoaded()
		{
		}

		private void HandleBoardLoaded()
		{
		}

		public void OnTapToContinue()
		{
		}

		private string GetLocalizedName()
		{
			return null;
		}
	}
}
