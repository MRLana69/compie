using System.Collections;
using SYBO.Common;
using SYBO.Subway;
using SYBO.Subway.Characters;
using SYBO.Subway.Pickups;
using UnityEngine;

public class LongMagnet : MonoBehaviour
{
	private Game game;

	private CharacterController characterController;

	private CharacterRendering characterRendering;

	private Character character;

	private CollisionNotifier coinMagnetCollider;

	public float pullSpeed;

	private VariableBool longMagnetSuction;

	public bool ShouldBeActive => false;

	public VariableBool LongMagnetSuction => null;

	public void Start()
	{
	}

	public void CoinHit(Collider collider)
	{
	}

	private IEnumerator PullPickupSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
	{
		return null;
	}

	public void Activate()
	{
	}

	public void Deactivate()
	{
	}
}
