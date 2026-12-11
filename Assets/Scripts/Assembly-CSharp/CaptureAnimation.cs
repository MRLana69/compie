using System;
using System.Collections;
using UnityEngine;

public class CaptureAnimation : AScreenCapture
{
	private Animation _animation;

	private string _animationName;

	private Action _onDone;

	private GameObject _coroutineObject;

	public CaptureAnimation(Animation animation, string captureFolder, string animationName, int width, int height, int fps, Camera camera, Action onDone)
		: base((string)null, 0, 0, (Camera[])null, 0)
	{
	}

	public CaptureAnimation(Animation animation, string captureFolder, string animationName, int width, int height, int fps, Camera[] camera, Action onDone)
		: base((string)null, 0, 0, (Camera[])null, 0)
	{
	}

	private IEnumerator CaptureAnimationToEnd()
	{
		return null;
	}

	public override void Cleanup()
	{
	}
}
