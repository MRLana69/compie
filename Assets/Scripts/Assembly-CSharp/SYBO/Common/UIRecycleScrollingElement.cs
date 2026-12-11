using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public class UIRecycleScrollingElement : MonoBehaviour
	{
		[SerializeField]
		[Space]
		private LayoutElement _layoutElement;

		public LayoutElement LayoutElement => null;

		public bool IsInitialized { get; set; }

		public virtual void InitializeElement()
		{
		}

		public virtual void CleanupElement()
		{
		}
	}
}
