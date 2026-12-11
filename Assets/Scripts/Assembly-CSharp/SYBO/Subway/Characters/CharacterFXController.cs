using System.Collections;
using UnityEngine;

namespace SYBO.Subway.Characters
{
	public class CharacterFXController : MonoBehaviour
	{
		[SerializeField]
		private Transform _dizzyStarsPrefab;

		[SerializeField]
		private float _starHeightOffset;

		[SerializeField]
		private float _dizzyDuration;

		[SerializeField]
		private Transform _bushLeavesPrefab;

		[SerializeField]
		private float _leavesDuration;

		[SerializeField]
		private Transform _jumpRollPrefab;

		[SerializeField]
		private float _jmupRollDespawnAddedDelay;

		[SerializeField]
		private Transform _grindSparkPrefab;

		private Game _game;

		private Hoverboard _hoverboard;

		private bool _dizzyStarsHeightOffsetSet;

		private Transform _dizzyStarsInstance;

		private IEnumerator _dizzyStarsDespawn;

		private void Awake()
		{
		}

		private void Character_OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
		}

		private void HandleBushStumble()
		{
		}

		private void HandleSideStumble()
		{
		}

		private IEnumerator DespawnCollisionEffect(Transform instance, float delay, bool activeDuringHoverboard = false, bool despawnOnDeath = false)
		{
			return null;
		}

		private void Character_OnCriticalHit(Character.CriticalHitType type)
		{
		}

		private void Character_OnLanding(Character character)
		{
		}

		private void HandleJumpRoll(Character character)
		{
		}

		private IEnumerator DespawnJumpRollEffect(Transform instance, Character character)
		{
			return null;
		}

		private void HandleGrind(Character character)
		{
		}

		private bool InGrind(Character character)
		{
			return false;
		}

		private IEnumerator DespawnGrindEffect(Transform instance, Character character)
		{
			return null;
		}
	}
}
