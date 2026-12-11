using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class ConditionalHighlightButton : SYBOButton
	{
		[SerializeField]
		protected GameObject _defaultStateRoot;

		[SerializeField]
		protected GameObject _highlightStateRoot;

		protected abstract bool IsHighlightCondition();

		protected void Refresh()
		{
		}
	}
}
