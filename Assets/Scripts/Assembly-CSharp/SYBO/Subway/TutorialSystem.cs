using System;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class TutorialSystem : ScriptableObjectSystem
	{
		[CompilerGenerated]
		private Action m_TutorialCompleted;

		[SerializeField]
		private EventChannel _playerMovedEvent;

		[SerializeField]
		private EventChannel _playerMovedEndEvent;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private float _rewindTime;

		[SerializeField]
		private float _fakeReviveDelay;

		[SerializeField]
		private float _fakeFallTime;

		[SerializeField]
		private float _fallHeightTarget;

		[SerializeField]
		private TutorialArrow _arrowPrefab;

		[SerializeField]
		private EventChannel _arrowUpEvent;

		[SerializeField]
		private EventChannel _arrowDownEvent;

		[SerializeField]
		private EventChannel _arrowLeftEvent;

		[SerializeField]
		private EventChannel _arrowRightEvent;

		[SerializeField]
		private EventChannel _hoverboardEnabled;

		[SerializeField]
		private CameraConfig _rewindCameraConfig;

		[SerializeField]
		private bool _debug;

		public Action PlayerRewindTriggered;

		private Transform _lastCheckpoint;

		private TutorialArrow _arrow;

		private bool _rewinding;

		private DeathCause _lastDeathCause;

		private float _time;

		private Vector3 _stumblePos;

		private Vector3 _stumbleGroundPos;

		private Vector3 _fallVelocity;

		private FTUEStepEvent _hoverboardFTUEEvent;

		public bool IsRunTutorialActive => false;

		public bool ShowTutorialUI => false;

		public bool HoverboardAllowed => false;

		public bool ShouldShowFinalHoverboardNudge => false;

		public bool IsShowingHoverboardTutorialUI { get; set; }

		public event Action TutorialCompleted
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

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		public void PlayerReachedCheckpoint(Transform transformReached)
		{
		}

		public void StartedRunTutorial()
		{
		}

		public void CompleteRunTutorial()
		{
		}

		public void AllowHoverboard()
		{
		}

		private void HandleHoverboardUsed()
		{
		}

		public void HoverboardEnabledOrFinalNudgeShown()
		{
		}

		public void RewindToLastCheckpoint()
		{
		}

		public void UpdateRewind()
		{
		}

		public void SetDeathCause(DeathCause deathCause)
		{
		}

		private void RewindDone()
		{
		}

		private void ShowUpArrow()
		{
		}

		private void ShowDownArrow()
		{
		}

		private void ShowLeftArrow()
		{
		}

		private void ShowRightArrow()
		{
		}

		private void ShowArrow(float rotation)
		{
		}

		public void StepCompleted(TutorialStep step)
		{
		}
	}
}
