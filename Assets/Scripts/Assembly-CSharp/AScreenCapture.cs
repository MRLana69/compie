using UnityEngine;

public abstract class AScreenCapture
{
	private string _captureFolder;

	private int _width;

	private int _height;

	private Camera[] _camera;

	private RenderTexture _renderTexture;

	private Texture2D _screenshotTexture;

	public AScreenCapture(string captureFolder, int width, int height, Camera[] camera, int antiAliasing = 8)
	{
	}

	public AScreenCapture(string captureFolder, int width, int height, Camera camera, int antiAliasing = 8)
	{
	}

	public virtual void Cleanup()
	{
	}

	protected void SaveScreenshot(string name)
	{
	}

	private void Screenshot(Camera camera)
	{
	}
}
