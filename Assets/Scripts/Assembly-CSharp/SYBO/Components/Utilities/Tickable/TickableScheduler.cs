using System;
using System.Collections.Generic;
using SYBO.Components.Utilities.Data;
using UnityEngine;

namespace SYBO.Components.Utilities.Tickable
{
	[Serializable]
	[ExecuteInEditMode]
	public class TickableScheduler : SingletonMonoBehaviour<TickableScheduler>
	{
		public const float TargetEditTimeFPS = 60f;

		[HideInInspector]
		public TickableEvent OnRegisteredTickablesChanged;

		private List<ITickable> _registeredTickables;

		private bool _isApplicationPaused;

		private bool _isApplicationFocused;

		private DelayedTickTimer _editTimeDelayedTickTimer;

		public bool IsPaused
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int RegisteredTickablesCount => 0;

		protected void OnApplicationFocus(bool hasFocus)
		{
		}

		protected void OnApplicationPause(bool isPaused)
		{
		}

		protected void OnEnable()
		{
		}

		public void Initialize()
		{
		}

		private void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected void Update()
		{
		}

		public void RegisterTickable(ITickable tickable)
		{
		}

		public void Tick(float deltaTime)
		{
		}

		public bool HasRegisteredTickable(ITickable tickable)
		{
			return false;
		}

		public void UnregisterTickable(ITickable tickable)
		{
		}

		private void UnregisterAllTickables()
		{
		}
	}
}
