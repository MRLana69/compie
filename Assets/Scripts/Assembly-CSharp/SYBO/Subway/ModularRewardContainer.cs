using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class ModularRewardContainer : MonoBehaviour, IRewardWidget
	{
		[SerializeField]
		protected TextMeshProLocalized _nameText;

		[SerializeField]
		protected Image _iconImage;

		protected UIItemVisualsSystem _itemVisualsSystem;

		public NameDisplayMode NameDisplayMode { get; set; }

		protected TextMeshProLocalized NameText => null;

		public virtual void SetData(RewardItemData rewardItemData)
		{
		}

		public virtual void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public virtual void Cleanup()
		{
		}
	}
}
