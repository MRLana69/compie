using SYBO.Common;
using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway
{
	public class DataHandlingPanel : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProClickLink _clickLink;

		private DataHandlingEvent _dataHandlingEvent;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void HandleOnLinkClicked(string link, int linkIndex)
		{
		}

		public void SendDataHandlingConfirmEvent()
		{
		}

		private void SendDataHandlingEvent(string action)
		{
		}
	}
}
