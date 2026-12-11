using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class IconCollection : ScriptableObject
	{
		private const string MenuName = "IconCollection";

		[SerializeField]
		private List<IDReferencedIcon> _icons;

		public Sprite GetIcon(string id)
		{
			return null;
		}
	}
}
