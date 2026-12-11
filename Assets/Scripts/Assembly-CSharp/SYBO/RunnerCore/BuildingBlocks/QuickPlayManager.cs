using System;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public abstract class QuickPlayManager : MonoBehaviour
	{
		public abstract bool TryAssignFromObject(UnityEngine.Object asset);

		public abstract bool IsAssignaleFromObject(UnityEngine.Object asset);
	}
	public abstract class QuickPlayManager<AssetType, T> : QuickPlayManager where AssetType : UnityEngine.Object where T : QuickPlayManager<AssetType, T>
	{
		[SerializeField]
		private AssetType _asset;

		public AssetType QuickPlayAsset => null;

		private void Awake()
		{
		}

		public override bool IsAssignaleFromObject(UnityEngine.Object asset)
		{
			return false;
		}

		public override bool TryAssignFromObject(UnityEngine.Object asset)
		{
			return false;
		}

		public static void SetAsset(AssetType asset)
		{
		}

		public static T GetOrCreateInstance()
		{
			return null;
		}

		public static void CreateInstance()
		{
		}

		public static Type GetAssetType()
		{
			return null;
		}
	}
}
