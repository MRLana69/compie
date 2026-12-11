using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TakeScreenshot : MonoBehaviour
{
	public int scale;

	private bool takeScreenshot;

	private float left;

	private float right;

	private float top;

	private float bottom;

	private float w;

	private float h;

	private float timeScaleReset;

	private bool _takingScreenshot;

	private int screenshotCount;

	private List<Camera> uiCameras;

	private bool uiCamerasEnabled;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void LimitsFromCameraProjectionMatrix()
	{
	}

	private void _Shoot()
	{
	}

	private IEnumerator TakeLargeScreenshot()
	{
		return null;
	}

	private Matrix4x4 PerspectiveOffCenter(float left, float right, float bottom, float top, float near, float far)
	{
		return default;
	}
}
