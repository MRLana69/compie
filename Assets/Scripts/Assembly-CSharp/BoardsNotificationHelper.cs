using UnityEngine;

public class BoardsNotificationHelper : MonoBehaviour
{
	[SerializeField]
	private UISprite notificationIcon;

	[SerializeField]
	private UILabel notificationLabel;

	[SerializeField]
	private UISprite exclamationMark;

	private bool _hasGoneToZero;

	private const float UPDATE_INTERVAL = 0.1f;

	private float _currentInterval;

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void RefreshNotification()
	{
	}
}
