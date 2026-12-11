using System.Collections.Generic;
using SYBO.Components.Pooling;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public class UIRecycleScrolling : MonoBehaviour
	{
		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private UIRecycleScrollingUpdateMode _updateMode;

		[SerializeField]
		private RectTransform _safeZoneRectTransform;

		[SerializeField]
		private bool _doSimpleSafeZoneCheck;

		[SerializeField]
		private SpawnPool _elementSpawnPool;

		[SerializeField]
		private UIRecycleScrollingSlot _scrollingSlotPrefab;

		[SerializeField]
		private bool _ignoreSafeZone;

		private List<UIRecycleScrollingSlot> _recycleScrollingSlots;

		private IRecycleScrollingProvider _provider;

		private Rect _safeZoneWorldRect;

		private bool _isDirty;

		private Vector3[] _reusableCornersArray;

		private Rect _reusableSlotRect;

		public IReadOnlyList<UIRecycleScrollingSlot> RecycleScrollingSlots => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetProvider(IRecycleScrollingProvider provider)
		{
		}

		public void NotifyNewData(bool markAsDirty = false)
		{
		}

		private bool HasValidElement(int i)
		{
			return false;
		}

		public void NotifyDataReordered()
		{
		}

		public void RefreshElements()
		{
		}

		private void HandleOnScrollRectScroll(Vector2 scroll)
		{
		}

		private void LateUpdate()
		{
		}

		public void UpdateRecycleScrolling()
		{
		}

		private bool IsInsideSafeRect(UIRecycleScrollingSlot recycleSlot)
		{
			return false;
		}

		public void CleanupElements(bool cleanupSlots = false)
		{
		}

		public void RemoveSpecificSlot(int slotIndex)
		{
		}

		private void FreeSlot(UIRecycleScrollingSlot recycleSlot, bool reparentElement)
		{
		}

		private void FillSlot(UIRecycleScrollingSlot recycleSlot, int index)
		{
		}

		private void ResetElementAnchor(RectTransform elementTransform)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
