using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class GameController : MonoBehaviour
	{
		[SerializeField]
		private BoolVariable _isInPlaystate;

		[SerializeField]
		private BoolVariable _isAlive;

		[SerializeField]
		private BoolVariable _runPaused;

		private void Awake()
		{
		}

		private void HandleApplicationPause(bool paused)
		{
		}

		private void HandleApplicationFocus(bool hasFocus)
		{
		}

		private void HandleOnLostFocus()
		{
		}
	}
}
