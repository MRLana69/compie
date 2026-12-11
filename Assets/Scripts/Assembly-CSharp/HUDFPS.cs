using System.Collections;
using UnityEngine;

public class HUDFPS : MonoBehaviour
{
	public Rect windowRect;

	public bool updateColor;

	public bool allowDrag;

	public float frequency;

	public int nbDecimal;

	private float accum;

	private int frames;

	private float accumTotal;

	private int framesTotal;

	private Color color;

	private Color minColor;

	private Color avgColor;

	private float minFpsMin;

	private float minFpsMax;

	private float fpsMin;

	private float fpsMax;

	private Rect windowRectPrev;

	private string sFPS;

	private string sMinFPS;

	private string sAvgFPS;

	private GUIStyle style;

	private float timeMaxFrame;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void StartFpsCounter()
	{
	}

	private void Reset()
	{
	}

	private IEnumerator FPS()
	{
		return null;
	}

	private void OnGUI()
	{
	}

	private void DoMyWindow(int windowID)
	{
	}
}
