using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Bootstraps;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class LoadingScreen : Slice
	{
		private const string LoadingKey = "ui.common.loading";

		[SerializeField]
		private GameObject[] _localizedItems;

		[SerializeField]
		private TextMeshProLocalized _playerTipText;

		[SerializeField]
		private TextMeshProLocalized _playerTipName;

		[SerializeField]
		private TextMeshProLocalized _loadingText;

		[SerializeField]
		private ProgressBar _progressBar;

		[SerializeField]
		private TMP_Text _gameVersionLabel;

		private BootstrapItemStateInfoAsync _bootstrapItemStateInfo;

		public override void PrepareShow()
		{
		}

		private void HandleOnBootstrapItemChanged()
		{
		}

		private void OnLocalizationLoaded()
		{
		}

		private (string, string) FindValidTip()
		{
			return default;
		}

		public override void PrepareHide()
		{
		}

		private void CleanBeforeDestroying()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
