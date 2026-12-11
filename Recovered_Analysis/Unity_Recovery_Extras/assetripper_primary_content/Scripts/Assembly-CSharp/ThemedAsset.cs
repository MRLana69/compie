using System;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

public class ThemedAsset : MonoBehaviour
{
	public Action OnAssetSpawned;

	public Action OnAssetDespawned;

	private ChunkRandomizer[] _nestedRandomizers;

	public void PlaceAssetAtParent(Transform parent, Vector3 localPosition)
	{
	}

	public void ApplyRandomizers(SyboRandom random)
	{
	}
}
