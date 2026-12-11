using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common
{
	public class EventChannelHandler : MonoBehaviour
	{
		[SerializeField]
		private List<EventChannelWrapper> _events;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
