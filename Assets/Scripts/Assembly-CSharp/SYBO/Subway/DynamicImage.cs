using System;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class DynamicImage : MonoBehaviour
	{
		[SerializeField]
		protected bool _setAtRuntime;

		[HideInInspector]
		[SerializeField]
		protected Image _image;

		private Func<Sprite> _spriteGetter;

		protected UIItemVisualsSystem _itemVisualsSystem;

		protected virtual void OnEnable()
		{
		}

		protected void SetSprite(Func<Sprite> spriteGetter)
		{
		}

		protected void UpdateImage()
		{
		}
	}
}
