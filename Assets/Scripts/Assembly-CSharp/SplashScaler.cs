using UnityEngine;

[ExecuteInEditMode]
public class SplashScaler : MonoBehaviour
{
	private const float iPhoneXresolution_height = 2436f;

	private const float iPhoneXresolution_width = 1125f;

	private bool passed;

	[SerializeField]
	private Camera cam;

	[SerializeField]
	private bool repositionNow;

	private void Update()
	{
	}
}
