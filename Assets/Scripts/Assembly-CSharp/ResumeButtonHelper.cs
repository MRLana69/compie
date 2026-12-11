using System.Collections;
using UnityEngine;

public class ResumeButtonHelper : MonoBehaviour
{
	private const float MIN_WAIT_TIME = 1f;

	private const float MAX_WAIT_TIME = 5f;

	[SerializeField]
	private UILabel label;

	private UIButtonOverlayOff _cachedOverlayHelper;

	private bool _buttonEnabled;

	private UIButtonOverlayOff overlayHelper => null;

	public bool isButtonEnabled => false;

	private void OnApplicationPause(bool pause)
	{
	}

	private IEnumerator EnableButtonWhenReady()
	{
		return null;
	}

	public void EnableButton()
	{
	}

	public void DisableButton()
	{
	}
}
