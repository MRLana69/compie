using System;
using UnityEngine;

[Serializable]
public class AudioClipInfo
{
	public AudioClip Clip;

	public float minPitch;

	public float maxPitch;

	public float minVolume;

	public float maxVolume;

	public AudioRolloffMode Rollof;

	public override string ToString()
	{
		return null;
	}
}
