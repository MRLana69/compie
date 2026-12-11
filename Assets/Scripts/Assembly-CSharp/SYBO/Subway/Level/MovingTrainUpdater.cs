using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class MovingTrainUpdater : MonoBehaviour
	{
		private class TrainAudioWrapper
		{
			private GameObject _passingTrainGameObject;

			private Transform _passingTrainTransform;

			private AudioSource _passingTrainAudioSource;

			private MovingTrain _currentPassingTrain;

			private float previousVolume;

			public MovingTrain CurrentPassingTrain => null;

			public TrainAudioWrapper(Transform parent)
			{
			}

			public void SetAudioClip(AudioClip clip)
			{
			}

			public void ResetPassingTrain()
			{
			}

			public void SetPassingTrain(MovingTrain train)
			{
			}

			public void Mute()
			{
			}

			public void Unmute()
			{
			}

			public void Pause(bool pause)
			{
			}

			public void UpdatePosition()
			{
			}
		}

		private const int MaxNumberOfTrainAudios = 3;

		private const float MaxPlayingDistance = 300f;

		private List<MovingTrain> _trains;

		private TrainAudioWrapper[] _audioWrappers;

		private Dictionary<MovingTrain, TrainAudioWrapper> _trainToAudioWrapperMap;

		private float _lastCameraPositionZ;

		private void Awake()
		{
		}

		private void Game_OnPauseChange(bool pause)
		{
		}

		private void OnSfxSettingChanged()
		{
		}

		private void UpdateSfxVolumeToSettings()
		{
		}

		public void SetAudioClip(AudioClip clip)
		{
		}

		public void AddMovingTrain(MovingTrain train)
		{
		}

		public void RemoveMovingTrain(MovingTrain train)
		{
		}

		private void Update()
		{
		}
	}
}
