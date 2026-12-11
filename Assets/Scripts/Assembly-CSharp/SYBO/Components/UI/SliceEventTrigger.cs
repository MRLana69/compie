using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class SliceEventTrigger : MonoBehaviour
	{
		[SerializeField]
		private List<Entry> _delegates;

		public List<Entry> Triggers
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void Execute(SliceEventTriggerType id)
		{
		}

		private void HandleInitialize()
		{
		}

		private void HandleOnPrepareShow()
		{
		}

		private void HandleOnShow()
		{
		}

		private void HandleOnUpdateContext()
		{
		}

		private void HandleOnViewFullyShown()
		{
		}

		private void HandleOnPrepareHide()
		{
		}

		private void HandleOnHide()
		{
		}

		private void HandleOnCleanup()
		{
		}
	}
}
