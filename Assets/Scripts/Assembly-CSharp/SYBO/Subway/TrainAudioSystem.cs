using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;
using UnityEngine.Audio;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class TrainAudioSystem : ScriptableObjectSystem
	{
		private class SortComparerHelper
		{
			private Comparison<MovingTrain> _cachedComparision;

			public float SubstractValue { get; private set; }

			public void Sort(ref List<MovingTrain> lst, float newValue)
			{
			}
		}

		[SerializeField]
		private int _numberOfSources;

		[SerializeField]
		private float _maxDistanceForTrainAudio;

		[SerializeField]
		private AudioClipInfo _passingTrainAudioClip;

		[SerializeField]
		private float _minDistance;

		[SerializeField]
		private float _maxDistance;

		[SerializeField]
		private BoolVariable _isGamePaused;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private AudioMixerGroup _effectsMixerGroup;

		[SerializeField]
		private bool _debug;

		private Queue<AudioSource> _availableAudioSources;

		private Dictionary<MovingTrain, AudioSource> _trainToSourceMapping;

		private List<MovingTrain> _movingTrains;

		private Transform _cameraTransform;

		private SortComparerHelper _movingTrainsComparerHelper;

		private bool _isCurrentlyMuted;

		public override void Initialize()
		{
		}

		private void OnSoundSettingsChanged()
		{
		}

		private void OnDisable()
		{
		}

		private void OnGamePaused(bool value)
		{
		}

		private void HandleMuteOrPause()
		{
		}

		private void SetupAudioSourceMapping()
		{
		}

		public void RegisterMovingTrain(MovingTrain train)
		{
		}

		public void UnregisterMovingTrain(MovingTrain train)
		{
		}

		public void Update()
		{
		}

		private void PlayAudio(MovingTrain train)
		{
		}

		private void StopAudio(MovingTrain train)
		{
		}
	}
}
