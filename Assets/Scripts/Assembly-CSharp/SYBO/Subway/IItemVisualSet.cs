using UnityEngine;

namespace SYBO.Subway
{
	public interface IItemVisualSet
	{
		Sprite Icon { get; }

		GameObject MenuModel { get; }
	}
}
