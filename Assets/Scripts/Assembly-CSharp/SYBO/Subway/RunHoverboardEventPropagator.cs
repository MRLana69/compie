using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class RunHoverboardEventPropagator : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private UnityEvent _laneChangedStarted;

		[SerializeField]
		private UnityEvent _laneChangedFinished;

		[SerializeField]
		private UnityEvent _startGlide;

		[SerializeField]
		private UnityEvent _endGlide;

		[SerializeField]
		private UnityEvent _doubleJump;

		[SerializeField]
		private UnityEvent _jump;

		[SerializeField]
		private UnityEvent _land;

		[SerializeField]
		private TeleportEffectController _teleportVFXPrefab;

		private TeleportEffectController _teleportVFX;

		public Animator HoverboardAnimator => null;

		public void StartGlide()
		{
		}

		public void EndGlide()
		{
		}

		public void Jump()
		{
		}

		public void DoubleJump()
		{
		}

		public void Land()
		{
		}

		public void LaneChangeStarted()
		{
		}

		public void LaneChangeFinished()
		{
		}

		public void Initialize(CharacterInfo character)
		{
		}

		public void Cleanup()
		{
		}

		private void CleanupTeleportVFX()
		{
		}

		public void StartEffects(CharacterInfo character)
		{
		}

		public void PauseEffects()
		{
		}
	}
}
