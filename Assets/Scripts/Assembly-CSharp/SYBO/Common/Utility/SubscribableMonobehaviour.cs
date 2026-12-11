using System;
using UnityEngine;

namespace SYBO.Common.Utility
{
	public class SubscribableMonobehaviour : MonoBehaviour
	{
		public Action OnUpdate;

		public Action OnLateUpdate;

		public Action OnFixedUpdate;

		public Action OnOnDisable;

		public Action OnOnEnable;

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void FixedUpdate()
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
		{
		}
	}
}
