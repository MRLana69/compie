using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class FlyingSpriteController : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private Camera _camera;

		private List<FlyingSpriteSetup> _setups;

		private List<FlyingSpriteOperation> _flyingSpriteOperations;

		private List<IFlyingSpriteListener> _listeners;

		private float _screenDiagonalWorldDistance;

		private float _contentPosZ;

		private void Awake()
		{
		}

		public void Initialize(List<FlyingSpriteSetup> setups)
		{
		}

		private void Update()
		{
		}

		public void RegisterListener(IFlyingSpriteListener listener)
		{
		}

		public void UnregisterListener(IFlyingSpriteListener listener)
		{
		}

		private void CleanOperations()
		{
		}

		private bool HasListenerForSpriteIdentifier(RewardItemData reward)
		{
			return false;
		}

		public void TriggerFlyingSprite(RewardItemData reward, Transform startPosition)
		{
		}

		private Vector3 GetDestination(IFlyingSpriteListener listener, RewardItemData reward)
		{
			return default;
		}

		private IFlyingSpriteListener GetListener(RewardItemData reward)
		{
			return null;
		}

		private FlyingSpriteSetup GetSetup(RewardItemData reward)
		{
			return null;
		}

		private float GetScreenDiagonalSize(Camera camera)
		{
			return 0f;
		}
	}
}
