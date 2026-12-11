using System;
using System.Collections;
using SYBO.Subway.Visuals;
using UnityEngine;

public class CharacterPickupParticles : MonoBehaviour
{
	[Serializable]
	private class EffectDetails
	{
		public Transform target;

		public float duration;

		public AnimationCurve scaleCurve;

		private Renderer _renderer;

		private Material _materialInstance;

		public Renderer Renderer => null;

		public Material MaterialInstance => null;
	}

	public static Vector3 coinEfxOffset;

	public GameObject CoinEFX;

	public GameObject PowerUpEFX;

	[OptionalField]
	public Transform master;

	public AudioClipInfo CoinPickup;

	public AudioClipInfo PowerUpPickup;

	public float CoinDistanceForStairway;

	private int coinStairway;

	private int flyWay;

	private int[] pentatonicScale;

	public AnimationCurve compressCurve;

	[SerializeField]
	private EffectDetails coinEffect;

	[SerializeField]
	private EffectDetails powerupEffect;

	private HuntTokenCollectVFXManager huntTokenCollectVFXManager;

	private void Start()
	{
	}

	private void OnJetpackStop()
	{
	}

	public void PickedUpCoin(Transform trans)
	{
	}

	private IEnumerator EffectCoroutine(EffectDetails details)
	{
		return null;
	}

	public void PickedUpPowerUp()
	{
	}

	public void PickedUpDefaultPowerUp()
	{
	}

	public void PickedUpHuntToken()
	{
	}
}
