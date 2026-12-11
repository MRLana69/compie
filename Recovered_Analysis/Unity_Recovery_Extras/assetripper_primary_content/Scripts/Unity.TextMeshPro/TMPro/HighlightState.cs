using UnityEngine;

namespace TMPro;

public struct HighlightState(Color32 color, TMP_Offset padding)
{
	public Color32 color = default;

	public TMP_Offset padding = default;

	public static bool operator ==(HighlightState lhs, HighlightState rhs)
	{
		return false;
	}

	public static bool operator !=(HighlightState lhs, HighlightState rhs)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(HighlightState other)
	{
		return false;
	}
}
