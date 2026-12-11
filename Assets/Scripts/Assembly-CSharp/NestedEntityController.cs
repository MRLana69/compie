using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

public class NestedEntityController : MonoBehaviour
{
	[SerializeField]
	private ThemedAsset _asset;

	private readonly List<SubwayEntity> _nestedEntities;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnAssetSpawned()
	{
	}

	private void OnAssetDespawned()
	{
	}
}
