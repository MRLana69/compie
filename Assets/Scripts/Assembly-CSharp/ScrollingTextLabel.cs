using System.Collections;
using UnityEngine;

public class ScrollingTextLabel : MonoBehaviour
{
	[SerializeField]
	private UILabel label;

	private bool _isScrolling;

	private Transform _labelTransform;

	private Color _labelBaseColor;

	private bool _destroyOnDisable;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void StartScrolling(string text, Vector3 startLocalPos, Vector3 endLocalPos, float duration, float fadeOutDuration, bool destroyWhenDone)
	{
	}

	private IEnumerator StartScrollingCoroutine(string text, Vector3 startLocalPos, Vector3 endLocalPos, float duration, float fadeOutDuration, bool destroyWhenDone)
	{
		return null;
	}
}
