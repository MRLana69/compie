using System.Collections;
using UnityEngine;

public class CaptureInGame : AScreenCapture
{
	private GameObject _coroutineObject;

	public CaptureInGame(string captureFolder, int width, int height, Camera camera)
		: base((string)null, 0, 0, (Camera[])null, 0)
	{
	}

	private IEnumerator CaptureAllFrames()
	{
		return null;
	}

	public override void Cleanup()
	{
	}
}
