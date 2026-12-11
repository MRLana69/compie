using SYBO.Subway.Characters;
using UnityEngine;

public class ProximityAudioPlayer : MonoBehaviour
{
	[SerializeField]
	private AudioClipInfo _clipInfo;

	[SerializeField]
	private float _maxZProximity;

	[SerializeField]
	private float _minZProximity;

	[SerializeField]
	private bool _useParentPosition;

	private bool _muted;

	private AudioSource _source;

	private Character _character;

	private void Start()
	{
	}

	private void OnSfxSettingChanged()
	{
	}

	public void ProximityBasedPlay()
	{
	}

	public void Stop()
	{
	}
}
