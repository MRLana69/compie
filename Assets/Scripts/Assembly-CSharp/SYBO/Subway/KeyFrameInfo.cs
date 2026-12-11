using System;

namespace SYBO.Subway
{
	[Serializable]
	public class KeyFrameInfo
	{
		public int Keyframe;

		public AudioClipInfo Audio;

		public CharacterAnimationAudio.AnimationCallback Callback;

		public AudioDurationType DurationType;

		public CharacterAnimatorConstants.Layer[] MutedOnLayers { get; set; }
	}
}
