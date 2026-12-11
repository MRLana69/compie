using SYBO.Subway.Characters;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
	private GameStats stats;

	private Character character;

	public void Start()
	{
	}

	private void OnJump(float jumpHeight, bool willPlaySound)
	{
	}

	private void OnRoll()
	{
	}

	private void OnPassedObstacle(Character.ObstaclePassType type)
	{
	}

	private void OnJumpOverTrain()
	{
	}

	private void OnCriticalHit(Character.CriticalHitType type)
	{
	}

	private void OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
	{
	}
}
