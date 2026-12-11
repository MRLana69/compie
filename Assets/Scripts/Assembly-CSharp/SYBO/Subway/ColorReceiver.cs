using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	[Serializable]
	public class ColorReceiver
	{
		[SerializeField]
		private int _colorIndex;

		[SerializeField]
		private Graphic[] _graphics;

		public void ApplyColor(string[] colors)
		{
		}

		public void ApplyColor(List<string> colors)
		{
		}
	}
}
