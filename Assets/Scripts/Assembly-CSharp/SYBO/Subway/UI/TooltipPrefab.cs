using System;
using System.Collections;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public abstract class TooltipPrefab : MonoBehaviour
	{
		private Transform _delayedParent;

		private MoveableTooltipBehaviour _moveableBehaviour;

		private TooltipParentContainerBehaviour _parentBehavior;

		[NonSerialized]
		public int TooltipInstanceId;

		public abstract string ContextName { get; }

		public abstract string TooltipId { get; }

		public abstract TooltipLocation Location { get; }

		public abstract void Initialize(TooltipData data);

		public void HideMe()
		{
		}

		public void ReParentTo(Transform parent)
		{
		}

		private void OnDisable()
		{
		}

		public virtual void OnTooltipClicked()
		{
		}

		private IEnumerator ReParent()
		{
			return null;
		}
	}
}
