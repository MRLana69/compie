using SYBO.Subway.ColorReceivers;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MilestoneReviveHintDisplay : BaseReviveHintDisplay
	{
		[SerializeField]
		private ProfileImageLoaderWidget[] _profileImages;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private MilestoneColorReceiver _milestoneColorReceiver;

		protected override void UpdateVisuals()
		{
		}

		protected override void UpdateHeader()
		{
		}

		protected override void UpdateDescription()
		{
		}

		private void HandleOpponentNameFetched(MetaPlayer player)
		{
		}

		private void LoadImages()
		{
		}

		private void LoadSchema()
		{
		}
	}
}
