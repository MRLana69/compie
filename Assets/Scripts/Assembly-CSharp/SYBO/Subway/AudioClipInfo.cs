using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class AudioClipInfo : ScriptableObject
	{
		[SerializeField]
		private AudioClip _clip;

		[SerializeField]
		private float _minPitch;

		[SerializeField]
		private float _maxPitch;

		[SerializeField]
		private float _minVolume;

		[SerializeField]
		private float _maxVolume;

		[SerializeField]
		private AudioRolloffMode _rolloff;

		[SerializeField]
		private BoolVariable _overrideMute;

		[SerializeField]
		private SubwayMixerGroup _mixerGroup;

		public virtual AudioClip Clip => null;

		public virtual float MinPitch
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float MaxPitch
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float MinVolume => 0f;

		public virtual float MaxVolume => 0f;

		public AudioRolloffMode Rolloff => AudioRolloffMode.Logarithmic;

		public BoolVariable OverrideMute => null;

		public SubwayMixerGroup MixerGroup => (SubwayMixerGroup)0;

		public override string ToString()
		{
			return null;
		}
	}
}
