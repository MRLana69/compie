using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class StoryboardBehaviour : PlayableBehaviour
{
	public Texture[] Frames;

	public override void OnPlayableCreate(Playable playable)
	{
	}
}
