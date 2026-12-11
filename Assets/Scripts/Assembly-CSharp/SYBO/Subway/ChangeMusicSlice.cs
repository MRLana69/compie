using System.Collections;
using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChangeMusicSlice : Slice
	{
		[SerializeField]
		private SettingsButtonWidget _settingsPrefab;

		[SerializeField]
		private Transform _settingsButtonRoot;

		private List<SettingsButtonWidget> _buttons;

		private string _currentMusic;

		private string _startingMusic;

		private SelectedMusicChangedDataEvent _analyticsEvent;

		private AbstractAssetLoader<AudioClip> _musicLoader;

		public override void PrepareShow()
		{
		}

		private void HandleOnSelectMusic(string music)
		{
		}

		private IEnumerator WaitFramesBeforeNotyfing()
		{
			return null;
		}

		public override void PrepareHide()
		{
		}

		private void OnMusicLoaded(AudioClip audioClip)
		{
		}

		private void OnMusicFailed()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
