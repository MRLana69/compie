using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class AnimPreviewerCaptureDialog : MonoBehaviour
	{
		[SerializeField]
		private GameObject _groupWaitingMessages;

		[Space]
		[SerializeField]
		private GameObject _waitingMessage;

		[SerializeField]
		private GameObject _completeMessage;

		private string _defaultOutput;

		private void Awake()
		{
		}

		public void OpenSettings()
		{
		}

		public void OpenWaiting()
		{
		}

		public void OpenComplete()
		{
		}

		private IEnumerator OpenCompleteMessage()
		{
			return null;
		}

		private void Close()
		{
		}

		private void OnDisable()
		{
		}
	}
}
