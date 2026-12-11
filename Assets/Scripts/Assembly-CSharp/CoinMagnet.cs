using System.Collections;
using SYBO.Common;
using SYBO.Subway.Characters;
using UnityEngine;

public class CoinMagnet : CharacterModifier
{
	private const int CoinMagnetAnimationLayer = 4;

	private const float CoinMagnetAnimationWeight = 0.9f;

	private const string AnimationNameHoldMagnet = "hold_magnet";

	private Character character;

	private CollisionNotifier coinMagnetCollisionNotifier;

	private CharacterRendering characterRendering;

	private Collider coinMagnetCollider;

	private Transform coinEFX;

	[SerializeField]
	private float pullSpeed;

	[SerializeField]
	private AudioClipInfo powerDownSound;

	private static CoinMagnet instance;

	public bool IsActive { get; private set; }

	public static CoinMagnet Instance => null;

	private AnimationState CoinMagnetAnimationState => null;

	public void Awake()
	{
	}

	public void Initialize()
	{
	}

	private void SetUpHoldAnimation()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnResetTeleportFX()
	{
	}

	private void Game_OnCharacterModelRecreated()
	{
	}

	public override void Reset()
	{
	}

	private void PlayCoinMagnetAnimation()
	{
	}

	public override IEnumerator Begin()
	{
		return null;
	}

	private void EndCoinMagnetLogic()
	{
	}

	public void CoinHit(Collider collider)
	{
	}
}
