using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Placeholders
{
	public class SynchronizedThemeAsset : MonoBehaviour
	{
		[SerializeField]
		private List<Component> _themedComponents;

		[HideInInspector]
		[SerializeField]
		public bool _canSynchronize;

		public List<Component> ThemedComponents => null;

		public bool CanSynchronize
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
