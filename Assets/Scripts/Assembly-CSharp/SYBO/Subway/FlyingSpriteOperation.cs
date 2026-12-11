using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class FlyingSpriteOperation
	{
		public Action<FlyingSpriteOperation> OnSpriteSpawned;

		public Action<FlyingSpriteOperation> OnSpriteDespawned;

		public Action<FlyingSpriteOperation> OnOperationCompleted;

		public Vector3 OutsetWorldPosition;

		public Vector3 TargetWorldPosition;

		public Transform RootTransform;

		public float FlightTime;

		public float SpawnTime;

		public int NumSpawns;

		public FlyingSprite Prefab;

		public RewardItemData RewardItem;

		public int CurrencyAmount;

		private List<FlyingSprite> _sprites;

		public bool IsActive => false;

		public int AmountPerSpawn => 0;

		public int LeftoverAmount => 0;

		public void Initialize()
		{
		}

		private void SpawnSprite(float delay)
		{
		}

		public void UpdateOperation()
		{
		}
	}
}
