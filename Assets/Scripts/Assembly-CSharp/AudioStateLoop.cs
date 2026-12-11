using System.Collections;
using SYBO.Components.Utilities;
using SYBO.Subway.Themes;
using UnityEngine;

public class AudioStateLoop : SingletonMonoBehaviour<AudioStateLoop>
{
	public AudioSource musicPlayer;

	private float musicVolume;

	private bool isOtherAudioPlaying;

	public float menuMusicVolume;

	public float ingameMusicVolume;

	public AudioClip jetpackLoop;

	public float jetpackVolume;

	public float jetpackMinPitch;

	public float jetpackMaxPitch;

	public AudioClip magnetLoop;

	public float magnetVolume;

	public float magnetMinPitch;

	public float magnetMaxPitch;

	public AudioClip mysteryBoxOpenSound;

	public float mysteryVolume;

	public AudioClip mysteryRewardShowSound;

	public float mysteryRewardVolume;

	public AudioClip celebrationTapSound;

	public float celebrationTapVolume;

	public AudioClip unlockSound;

	public float unlockSoundVolume;

	public AudioClip reviveSound;

	public float reviveVolume;

	public float revivePauseTime;

	public float reviveFadeUpTime;

	private AudioSource jetpackSource;

	private AudioSource magnetSource;

	private AudioSource mysterySource;

	private AudioSource mysteryRewardSource;

	private AudioSource celebrationTapSource;

	private AudioSource reviveSource;

	private AudioSource unlockSource;

	private bool hasPlayedIntro;

	private bool _resumeJetpackOnUnpause;

	private bool _resumeCoinMagnetOnUnpause;

	public float fadeDownTime;

	public float pauseTime;

	public float fadeUpTime;

	protected override void SubclassInitialize()
	{
	}

	protected void Start()
	{
	}

	private void OnPauseChange(bool isPaused)
	{
	}

	private void OnThemeChanged(Theme theme)
	{
	}

	private void OnMusicSettingChanged()
	{
	}

	public void ForceStopMusic()
	{
	}

	private void OnSfxSettingChanged()
	{
	}

	private void UpdateMusicPlayer()
	{
	}

	private void SetGameSoundVolume()
	{
	}

	public void OnApplicationPause(bool pause)
	{
	}

	private IEnumerator ResumeSoundAfterFrames(int frames)
	{
		return null;
	}

	public void PlayCelebrationOpenSound()
	{
	}

	public void PlayRewardMysterySound()
	{
	}

	public void PlayCelebrationTapSound()
	{
	}

	public void PlayUnlockSound()
	{
	}

	public void PlayReviveSound()
	{
	}

	private IEnumerator MusicFader(float timeFadeUp, float timePauseTime)
	{
		return null;
	}

	public void ChangeLoop(AudioState audioState)
	{
	}

	public void PlayLoop(AudioSource audioSource)
	{
	}

	public void PlayLoop(AudioSource audioSource, float minPitch, float maxPitch)
	{
	}

	public void StopLoop(AudioSource audioSource)
	{
	}
}
