using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public struct GradientColorKey(Color col, float time)
{
	public Color color = default;

	public float time = 0f;
}
