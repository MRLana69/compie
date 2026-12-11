using System.Collections;
using UnityEngine;

public class UIPanelStaticDelayer : MonoBehaviour
{
	private bool inited;

	[SerializeField]
	private int framesToWait;

	[SerializeField]
	private bool refreshOnEnable;

	private UIPanel _panel;

	private void Awake()
	{
	}

	private void OrderStaticDelay()
	{
	}

	private void OnEnable()
	{
	}

	public IEnumerator SetStaticDelayed(int delayFrames, UIPanel panel)
	{
		return null;
	}
}
