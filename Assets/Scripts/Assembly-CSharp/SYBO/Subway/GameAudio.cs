using System.Collections;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.AssetManagement;
using SYBO.Subway.Meta;
using UnityEngine;
using UnityEngine.Audio;

namespace SYBO.Subway
{
	public class GameAudio : AudioHandler
	{
		private const string EffectsVolumeParameter = "EffectsVolume";

		private const string MusicVolumeParameter = "MusicVolume";

		private const string UIVolumeParameter = "UIVolume";

		[SerializeField]
		private AudioSource _musicAudioSource;

		[SerializeField]
		private float _resetMusicTime;

		[SerializeField]
		private AudioClipInfo _introGameStartAudio;

		[SerializeField]
		private AudioClipInfo _mysteryBoxOpenAudio;

		[SerializeField]
		private AudioClipInfo _plingAudio;

		[SerializeField]
		private AudioClipInfo _mysteryBoxRewardShowAudio;

		[SerializeField]
		private AudioClipInfo _celebrationTapAudio;

		[SerializeField]
		private AudioClipInfo _unlockAudio;

		[SerializeField]
		private AudioClipInfo _tierUnlockAudio;

		[SerializeField]
		private AudioClipInfo _guiCashAudio;

		[SerializeField]
		private AudioClipInfo _coinCountup;

		[SerializeField]
		private AudioClipInfo _newHighscore;

		[SerializeField]
		private AudioClipInfo _normalDropdownSound;

		[SerializeField]
		private AudioClipInfo _specialDropdownSound;

		[SerializeField]
		private AudioClipInfo _guardProximityAudio;

		[SerializeField]
		private AudioClipInfo _guiTap;

		[SerializeField]
		private AudioClipInfo _guiClosePopup;

		[SerializeField]
		private EventChannel _mainMenuFullyShown;

		[SerializeField]
		private EventChannel _mysteryBoxOpenAudioEvent;

		[SerializeField]
		private EventChannel _plingAudioEvent;

		[SerializeField]
		private EventChannel _guiTapEvent;

		[SerializeField]
		private EventChannel _guiClosePopupEvent;

		[SerializeField]
		private EventChannel _playerStartedRunEvent;

		[SerializeField]
		private EventChannelFloat _startCoinCountup;

		[SerializeField]
		private EventChannel _stopCoinCountup;

		[SerializeField]
		private EventChannel _playHighscoreAuido;

		[SerializeField]
		private EventChannel _playNormalDropdownSound;

		[SerializeField]
		private EventChannel _playSpecialDropdownSound;

		[SerializeField]
		private EventChannel _playGuardProximityAudio;

		[SerializeField]
		private EventChannel _playUnlockTierAudio;

		[SerializeField]
		private EventChannel _playGuiCashAudio;

		[SerializeField]
		private EventChannel _stopAllGameAudioSources;

		[SerializeField]
		private float _coinCountupSpacing;

		[SerializeField]
		private AudioMixer _mixer;

		[SerializeField]
		private BoolVariable _isGamePaused;

		[SerializeField]
		private EventAudioMapping[] _mapping;

		private IEnumerator _coinCountupCoroutine;

		private ThemeConfig _theme;

		private AbstractAssetLoader<AudioClip> _musicLoader;

		private Dictionary<SubwayMixerGroup, float> _initialVolumes;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnProfileLoaded(ProfileModel profile)
		{
		}

		private void OnSelectedMusicChanged()
		{
		}

		private void Start()
		{
		}

		private void OnSoundSettingsChanged()
		{
		}

		private void OnGamePausedChanged(bool gamePaused)
		{
		}

		private void StoreInitialVolumes()
		{
		}

		private void OnThemeSystemSequenceStarted(string cityId)
		{
		}

		private void OnThemeSystemThemeLoadedSuccess(ThemeConfig theme)
		{
		}

		private void PlaySelectedOrThemeMusic()
		{
		}

		private void OnMusicLoaded(AudioClip musicAudioClip)
		{
		}

		private void OnMusicLoadingFailed()
		{
		}

		private void SelectMusic(AudioClip musicAudioClip)
		{
		}

		private void UpdateMusicVolume(float volume)
		{
		}

		private void PlayMusic()
		{
		}

		private void SetMusicMuteState(bool mute)
		{
		}

		private void SetEffectsMuteState(bool mute)
		{
		}

		private void SetUIMuteState(bool mute)
		{
		}

		private void PlayRunStartAudio()
		{
		}

		private void PlayMysteryBoxOpenAudio()
		{
		}

		private void PlayPlingAudio()
		{
		}

		private void PlayMysteryBoxRewardShow()
		{
		}

		private void PlayCelebrationTapAudio()
		{
		}

		private void PlayUnlockAudio()
		{
		}

		private void PlayUnlockTierAudio()
		{
		}

		private void PlayGuiCash()
		{
		}

		private void PlayGuiTap()
		{
		}

		private void PlayGuiClosePopup()
		{
		}

		private void PlayHighScoreAudio()
		{
		}

		private void HandlePlayerStartedRun()
		{
		}

		private void PlayCoinCountup(float playTime)
		{
		}

		private void StopCoinCountup()
		{
		}

		private void PlayNormalDropdownSound()
		{
		}

		private void PlaySpecialDropdownSound()
		{
		}

		private void PlayGuardProximityAudio()
		{
		}

		private IEnumerator CoinCountupReplay(float playTime, float coinCountupStartTime, AudioSource coinCountupSource)
		{
			return null;
		}

		private static string GetAudioMixerParameter(SubwayMixerGroup mixerGroup)
		{
			return null;
		}

		private void SetMuteState(bool mute, SubwayMixerGroup mixerGroup)
		{
		}
	}
}
