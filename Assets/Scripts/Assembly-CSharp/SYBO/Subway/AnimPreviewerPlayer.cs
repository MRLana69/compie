using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerPlayer : MonoBehaviour
	{
		private const string NoClipMessage = "NO CLIP SELECTED YET!!";

		private const string NoFramesMessageFormat = "{0}/{1}";

		[SerializeField]
		private TMP_Text _framesLabel;

		[SerializeField]
		private TMP_Text _clipsLabel;

		[SerializeField]
		private Text _showButtonText;

		[SerializeField]
		private GameObject _contentRoot;

		[SerializeField]
		private Button _stopButton;

		[SerializeField]
		private Button _playButton;

		[SerializeField]
		private Button _pauseButton;

		[SerializeField]
		private Button _showMenuButton;

		[SerializeField]
		[Space]
		private Slider _slider;

		private CharacterGraphics _characterGraphics;

		private PlayableGraph _playableGraph;

		private AnimationPlayableOutput _playableOutput;

		private AnimationClipPlayable _playable;

		private AnimationClip _currentClip;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void Init(CharacterGraphics characterGraphics, AnimationClip clip)
		{
		}

		private void UpdateStats()
		{
		}

		private void UpdateClip()
		{
		}

		private void UpdateFrames()
		{
		}

		public void Dispose()
		{
		}

		private void EnableButtons(bool enable)
		{
		}

		private void HandleShowMenu()
		{
		}

		private void InitSlider()
		{
		}

		private void HandleSliderChange(float frame)
		{
		}

		private void CreatePlayableWrapper()
		{
		}

		public void PlayCharacterAnimation()
		{
		}

		public void StopCharacterAnimation()
		{
		}

		public void PauseCharacterAnimation()
		{
		}

		public void SetAnimationToFrame(int frame)
		{
		}

		public float GetTotalTime()
		{
			return 0f;
		}

		public int GetTotalFrames()
		{
			return 0;
		}

		public float GetCurrentTime()
		{
			return 0f;
		}

		public int GetCurrentFrame()
		{
			return 0;
		}

		public float GetFrameRate()
		{
			return 0f;
		}

		public void SetFrameRate(float value)
		{
		}

		private bool IsPlayable()
		{
			return false;
		}
	}
}
