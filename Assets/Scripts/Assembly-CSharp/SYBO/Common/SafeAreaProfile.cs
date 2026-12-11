using System;
using UnityEngine;

namespace SYBO.Common
{
	[Serializable]
	public class SafeAreaProfile
	{
		[SerializeField]
		private Rect _portraitSafeArea;

		[SerializeField]
		private Rect _portraitUpsideDownSafeArea;

		[SerializeField]
		private string _model;

		public string Model => null;

		public Rect PortraitSafeArea => default;

		public Rect PortraitUpsideDownSafeArea => default;
	}
}
