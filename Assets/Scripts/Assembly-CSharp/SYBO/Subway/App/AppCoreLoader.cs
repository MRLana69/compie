using UnityEngine;

namespace SYBO.Subway.App
{
	public class AppCoreLoader : MonoBehaviour
	{
		private const int MaxFramesToSkip = 2;

		private AppCore _appCore;

		private AppManagers _managers;

		private bool _skipFrame;

		private int _skipFrameCount;

		private void Awake()
		{
		}

		private void OnFocusChanged(bool hasFocus)
		{
		}

		private void OnPauseChanged(bool pauseStatus)
		{
		}

		private void Update()
		{
		}
	}
}
