using UnityEngine.Scripting;

namespace UnityEngine;

internal class SliderState
{
	public float dragStartPos;

	public float dragStartValue;

	public bool isDragging;

	[UnityEngine.Scripting.RequiredByNativeCode]
	public SliderState()
	{
	}
}
