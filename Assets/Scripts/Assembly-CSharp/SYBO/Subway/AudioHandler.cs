using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace SYBO.Subway
{
	public class AudioHandler : MonoBehaviour
	{
		[SerializeField]
		private int _numberOfAudioSources;

		[SerializeField]
		private AudioMixerGroup _effectsMixerGroup;

		[SerializeField]
		private AudioMixerGroup _musicMixerGroup;

		[SerializeField]
		private AudioMixerGroup _uiMixerGroup;

		[SerializeField]
		protected bool _debug;

		protected List<AudioSource> _audioSources;

		protected void SetupAudioSources()
		{
		}

		private AudioSource CreateAudioSource()
		{
			return null;
		}

		private AudioSource GetAvailableSource()
		{
			return null;
		}

		protected AudioSource PlayClip(AudioClipInfo clip)
		{
			return null;
		}

		protected void StopAllSources()
		{
		}

		protected AudioMixerGroup GetAudioMixerGroup(SubwayMixerGroup group)
		{
			return null;
		}
	}
}
