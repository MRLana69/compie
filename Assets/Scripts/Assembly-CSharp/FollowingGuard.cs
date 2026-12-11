using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Subway;
using SYBO.Subway.Characters;
using SYBO.Subway.Placeholders.Lifecycles;
using UnityEngine;

public class FollowingGuard : MonoBehaviour
{
	[Serializable]
	public class CatchAnimationSet
	{
		public AnimationClip avatar;

		public AnimationClip guard;

		public AnimationClip dog;

		public float catchAvatarAnimationPlayOffset;

		public float waitTimeBeforeScreen;
	}

	[Serializable]
	public class DefaultAnimations
	{
		public AnimationClip[] introGuard;

		public AnimationClip[] introDog;

		public AnimationClip[] runGuard;

		public AnimationClip[] runDog;

		public AnimationClip[] jumpGuard;

		public AnimationClip[] jumpDog;

		public AnimationClip[] hangtimeGuard;

		public AnimationClip[] hangtimeDog;

		public AnimationClip[] landingGuard;

		public AnimationClip[] landingDog;

		public AnimationClip[] dodgeLeftGuard;

		public AnimationClip[] dodgeLeftDog;

		public AnimationClip[] dodgeRigthGuard;

		public AnimationClip[] dodgeRightDog;

		public AnimationClip[] rollGuard;

		public AnimationClip[] rollDog;

		public AnimationClip[] catchupGuard;

		public AnimationClip[] deathByTrainGuard;

		public AnimationClip[] deathByTrainDog;
	}

	public delegate void OnCatchPlayerDelegate(string currentChartacterCatch, float catchUpTime, float waitTimeBeforeScreen);

	[SerializeField]
	private DefaultAnimations defaultAnimations;

	[SerializeField]
	private CatchAnimationSet[] caughtLeft;

	[SerializeField]
	private CatchAnimationSet[] caughtRight;

	[SerializeField]
	private float distanceToCharacterMin;

	[SerializeField]
	private float distanceToCharacterMax;

	[SerializeField]
	private float catchUpDuration;

	[SerializeField]
	private float resetCatchUpDuration;

	[SerializeField]
	private float lastGroundedSmoothTime;

	[SerializeField]
	private float xSmoothTime;

	[SerializeField]
	private float gravity;

	[SerializeField]
	private Transform[] enemies;

	[SerializeField]
	private int debugCatchAnimationToPlay;

	[SerializeField]
	private float guardProximityLoopVolume;

	[HideInInspector]
	[SerializeField]
	private PlaceholderLifecycle _placeholderLifecycle;

	private EnemiesRig _enemiesData;

	private Animation guardAnimation;

	private Animation dogAnimation;

	public bool isShowing;

	public OnCatchPlayerDelegate OnCatchPlayer;

	private string currentAvatarStumbleDeath;

	private string previusAvatarCaughtAnimLeft;

	private string previusAvatarCaughtAnimRight;

	private float y;

	private bool closeToCharacter;

	private float distanceToCharacter;

	private float lastGroundedSmooth;

	private float lastGroundedVelocity;

	private string previusAvatarStumbleDeath;

	private float verticalSpeed;

	private bool caught;

	private SmoothDampFloat x;

	private Renderer[] enemyRenderers;

	private Vector3[] enemiesStartPos;

	private Game game;

	private CharacterController characterController;

	private Character character;

	private CharacterRendering characterRendering;

	private static FollowingGuard instance;

	public static FollowingGuard Instance => null;

	public void Initialize()
	{
	}

	private void ReplaceSharedPrefab()
	{
	}

	private Transform GetChildTransformByName(string name, Transform current)
	{
		return null;
	}

	private void Game_OnCharacterModelRecreated()
	{
	}

	private void OnSfxSettingChanged()
	{
	}

	private void InitializeClips(Animation animationComponent, List<AnimationClip> addedClips, AnimationClip[] clips)
	{
	}

	private void SetupAvatarAnimationsStates(Animation animation, AnimationClip animationClip)
	{
	}

	private void SetupDogGuardAnimationsStates(Animation animation, AnimationClip animationClip)
	{
	}

	private void HandleOnPauseChange(bool pause)
	{
	}

	public void ResetModelRootPosition()
	{
	}

	public void Restart(bool closeToCharacter)
	{
	}

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}

	public void CatchUp()
	{
	}

	public void CatchUp(float duration)
	{
	}

	public void ResetCatchUp()
	{
	}

	public void ResetCatchUp(float duration)
	{
	}

	public IEnumerator ResetCatchUpCoroutine(float duration)
	{
		return null;
	}

	public void MuteProximityLoop()
	{
	}

	public void PlayIntro()
	{
	}

	private string[] ReturnRandomAnimations(AnimationClip[] guardAnimations, AnimationClip[] dogAnimations)
	{
		return null;
	}

	private void OnChangeTrack(Character.OnChangeTrackDirection direction)
	{
	}

	private void OnRoll()
	{
	}

	private void OnRollNoAnimation()
	{
	}

	private IEnumerator RollCoroutine(float delay)
	{
		return null;
	}

	private void OnJump(float jumpHeight, bool willPlaySound)
	{
	}

	public void Jump(float delay)
	{
	}

	private IEnumerator JumpCoroutine(float delay)
	{
		return null;
	}

	private void JumpAnimation()
	{
	}

	private void HandleOnHangtime()
	{
	}

	private IEnumerator HangtimeCoroutine(float delay)
	{
		return null;
	}

	private void HandleOnLanding(Transform characterTransform)
	{
	}

	private IEnumerator LandingCoroutine(float delay)
	{
		return null;
	}

	public void CatchPlayer(float pos)
	{
	}

	public void HitByTrainSequence()
	{
	}

	public IEnumerator HitByTrainSequenceCoroutine()
	{
		return null;
	}

	public void ShowEnemies(bool vis)
	{
	}

	public void LateUpdate()
	{
	}

	public void OnValidate()
	{
	}
}
