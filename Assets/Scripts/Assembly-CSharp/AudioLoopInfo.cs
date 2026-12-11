using System;
using UnityEngine;

[Serializable]
public class AudioLoopInfo
{
	public AudioClip[] clips;

	public float minStartTime;

	public float maxStartTime;

	public float minStartPitch;

	public float maxStartPitch;

	public float minStartVolume;

	public float maxStartVolume;

	public float minTargetPitch;

	public float maxTargetPitch;

	public float minTargetVolume;

	public float maxTargatVolume;

	public float minStopTime;

	public float maxStopTime;

	public float minStopPitch;

	public float maxStopPitch;

	public AudioRolloffMode Rollof;
}
