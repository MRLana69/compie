using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class KeyFrameAudioEventObject : ScriptableObject
	{
		public string AnimationClipName;

		public CharacterAnimatorConstants.Layer[] MutedOnLayers;

		public KeyFrameInfo[] KeyFrameInfomation;
	}
}
