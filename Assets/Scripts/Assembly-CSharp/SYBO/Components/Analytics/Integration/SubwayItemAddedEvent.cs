using InApp;
using Info;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayItemAddedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly int Source;

		[SerializeField]
		public readonly long SourceId;

		[SerializeField]
		public readonly string SourceMetaOrNull;

		[SerializeField]
		public readonly string ItemTitleId;

		[SerializeField]
		public readonly int ItemType;

		[SerializeField]
		public readonly long ItemBalanceAfter;

		[SerializeField]
		public readonly long ItemDelta;

		[SerializeField]
		public readonly long InstanceId;

		public override string EventName => null;

		public SubwayItemAddedEvent(ObtainableItemSource source, long sourceId, string sourceMetaOrNull, string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long itemDelta)
		{
		}

		public SubwayItemAddedEvent(ObtainableItemSource source, long sourceId, string sourceMetaOrNull, string itemTitleId, InAppItemModel.ItemType itemType, long itemBalanceAfter, long itemDelta, long instanceId)
		{
		}
	}
}
