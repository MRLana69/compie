using System;
using UnityEngine;

namespace SYBO.Subway;

[Serializable]
public struct IntInterval
{
	[SerializeField]
	private int _start = 0;

	[SerializeField]
	private int _end = 0;

	public int Start => 0;

	public int End => 0;

	public IntInterval(int start, int end)
	{
	}

	public int GetLength()
	{
		return 0;
	}
}
