using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Common
{
	public class CollisionNotifier : MonoBehaviour
	{
		private bool _initialized;

		private Collider _collider;

		public List<Collider> CollisionsEnterThisFrame;

		public List<Collider> CollisionsExitThisFrame;

		[CompilerGenerated]
		private Action<Collider> m_TriggerEnter;

		[CompilerGenerated]
		private Action<Collider> m_TriggerExit;

		public Collider Collider => null;

		public event Action<Collider> TriggerEnter
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<Collider> TriggerExit
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void Initialize()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		public void ClearFrame()
		{
		}
	}
}
