using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI
{
	public class FillFollower : MonoBehaviour
	{
		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private RectTransform _fillTip;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private bool IsSetupValid()
		{
			return false;
		}
	}
}
