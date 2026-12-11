using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public abstract class TrackEvent : MonoBehaviour
	{
		[SerializeField]
		private float _probability;

		protected Transform _transform;

		private TrackObject _trackObject;

		protected bool _launched;

		[CompilerGenerated]
		private Action m_Launching;

		[CompilerGenerated]
		private Action m_Stopped;

		public event Action Launching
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

		public event Action Stopped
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

		protected virtual void Initialize()
		{
		}

		private void Start()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected abstract void Launch();

		protected void EvaluateAndLaunchEvent()
		{
		}

		protected virtual void TrackObject_OnActivate()
		{
		}

		protected virtual void TrackObject_OnDeactivate()
		{
		}
	}
}
