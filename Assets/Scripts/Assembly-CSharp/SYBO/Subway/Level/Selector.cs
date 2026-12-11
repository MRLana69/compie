using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class Selector : MonoBehaviour
	{
		private bool _initialized;

		protected Transform _transform;

		[CompilerGenerated]
		private Action<List<Selector>> m_PerformingSelection;

		public bool Initialized => false;

		internal event Action<List<Selector>> PerformingSelection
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

		protected virtual void Awake()
		{
		}

		private void OnDisable()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void Initialize()
		{
		}

		public virtual void PerformSelection(List<GameObject> objectsToVisit)
		{
		}

		public void PerformSelection(List<GameObject> objectsToVisit, List<Selector> subSelectors)
		{
		}

		protected void InitializeCheck()
		{
		}
	}
}
