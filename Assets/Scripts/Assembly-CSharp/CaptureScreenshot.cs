using UnityEngine;

public class CaptureScreenshot : AScreenCapture
{
	public CaptureScreenshot(string captureFolder, string fileName, int width, int height, Camera camera)
		: base((string)null, 0, 0, (Camera[])null, 0)
	{
	}

	public CaptureScreenshot(string captureFolder, string fileName, int width, int height, Camera[] camera)
		: base((string)null, 0, 0, (Camera[])null, 0)
	{
	}
}
