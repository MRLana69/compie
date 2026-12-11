using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Subway;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters;
using UnityEngine;

public class Revive : MonoBehaviour
{
	public delegate void OnSwitchToRunningDelegate();

	public delegate void OnReviveDelegate();

	private Game game;

	private Character character;

	public float WaitForParticlesDelay;

	public float RemoveObstaclesDistance;

	private MainCamera _mainCamera;

	private ParticleSystem _reviveParticles;

	private ReviveFX _reviveFX;

	[SerializeField]
	private AnimationClip ReviveAnimationClip;

	private static Revive instance;

	[CompilerGenerated]
	private OnSwitchToRunningDelegate m_OnSwitchToRunning;

	[CompilerGenerated]
	private OnReviveDelegate m_OnRevive;

	public static Revive Instance => null;

	public event OnSwitchToRunningDelegate OnSwitchToRunning
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event OnReviveDelegate OnRevive
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Start()
	{
	}

	public void SendRevive(bool revivedWithAds, bool adsWasAvailable, bool adsFailed)
	{
	}

	public void SendSkipRevive()
	{
	}

	private IEnumerator ReviveNow(bool revivedWithAds, bool adsWasAvailable, bool adsFailed)
	{
		return null;
	}
}
