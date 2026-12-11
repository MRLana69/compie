using System.Collections;
using UnityEngine;

namespace SYBO.Common
{
	public class ScreenshotTaker : MonoBehaviour
	{
		private const string SCREENSHOT_TIME_FORMAT = "HH.mm.ss";

		private const string SCREENSHOT_FILE_FORMAT = "Screenshot - @{0}x - {1}{2}";

		private const string SCREENSHOT_EXTENSION = ".png";

		[SerializeField]
		private string _screenshotPath;

		[SerializeField]
		private int _supersizeFactor;

		[SerializeField]
		private float _captureInterval;

		[SerializeField]
		private KeyCode _manualCaptureKey;

		private float _captureTimer;

		private void Update()
		{
		}

		private void TakeScreenshot()
		{
		}

		private IEnumerator TakeScreenshotCoroutine()
		{
			return null;
		}
	}
}
