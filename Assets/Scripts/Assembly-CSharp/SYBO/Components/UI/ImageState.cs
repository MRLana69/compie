using System;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Components.UI
{
	[Serializable]
	internal class ImageState : ObjectState<Image>
	{
		[SerializeField]
		private Color _savedColor;

		[SerializeField]
		private Sprite _savedSprite;

		public override void Save()
		{
		}

		public override void Apply()
		{
		}
	}
}
