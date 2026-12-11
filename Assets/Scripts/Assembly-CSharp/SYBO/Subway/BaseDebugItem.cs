using SYBO.Common.DeviceRating;
using UnityEngine;

namespace SYBO.Subway
{
	public class BaseDebugItem : MonoBehaviour
	{
		[FlagEnumCustomDrawer]
		[SerializeField]
		private DebugItemVisibility _hideOn;

		protected virtual void Awake()
		{
		}

		private void HideIfNeeded(DebugItemVisibility buildType)
		{
		}
	}
}
