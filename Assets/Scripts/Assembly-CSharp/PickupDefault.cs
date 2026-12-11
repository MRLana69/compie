using SYBO.Subway.Pickups;
using UnityEngine;

public class PickupDefault : MonoBehaviour
{
	public delegate void ActivateDelegate();

	public MeshRenderer meshRenderer;

	public Glow glow;

	public MeshRenderer[] rings;

	public bool ShouldSpawnParticles;

	private Collider parentCollider;

	public ActivateDelegate ActivatePickup;

	public bool IsVisible => false;

	public bool IsActive { get; private set; }

	private void Awake()
	{
	}

	public static PickupType ConvertSubclassInstanceToPickupType(PickupDefault pickupDefault)
	{
		return (PickupType)0;
	}

	private Collider FindParentCollider(Transform current)
	{
		return null;
	}

	private void SetVisible(bool isVisible)
	{
	}

	private void OnActivate()
	{
	}

	private void OnDeactivate()
	{
	}

	private void OnValidate()
	{
	}

	public void Activate()
	{
	}

	public void Deactivate()
	{
	}
}
