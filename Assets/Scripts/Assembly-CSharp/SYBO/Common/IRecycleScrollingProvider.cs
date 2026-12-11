using UnityEngine;

namespace SYBO.Common
{
	public interface IRecycleScrollingProvider
	{
		int GetNumberOfChildren(UIRecycleScrolling scrolling);

		Transform GetElementParent(UIRecycleScrolling scrolling, int index);

		UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index);

		void BuildElement(UIRecycleScrollingElement element, int index);
	}
}
