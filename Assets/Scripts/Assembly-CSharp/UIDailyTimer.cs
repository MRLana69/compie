using UnityEngine;

public class UIDailyTimer : MonoBehaviour
{
	[SerializeField]
	private UILabel _timerLabel;

	private bool _refreshPage;

	private int _totalSeconds;

	private void Update()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}
}
