using UI.Helpers;

public static class HoverboardClickAnimationManager
{
	private const float HOVERBOARD_CLICK_ANIMATION_DELAY = 2.8f;

	private const int IN_TUTORIAL_RUN_STEP = 0;

	private const int SECOND_STEP = 1;

	private const int LAST_STEP = 2;

	private const int TUTORIAL_OVER = 3;

	public static HoverboardClickingAnimationHelper hoverboardClickingAnimationHelper { get; set; }

	public static bool HasPossibilityOfShowingClickAnimation()
	{
		return false;
	}

	public static void CheckIfShouldShowClickAnimation()
	{
	}

	private static bool CanShowClickingAnimationInCurrentSession()
	{
		return false;
	}

	private static bool AreTutorialStepRequirementsReached(int tutorialStep)
	{
		return false;
	}

	private static void ShowClickingAnimationWithDelay(float delay)
	{
	}

	private static void ShowClickingAnimation()
	{
	}

	private static bool CanShowClickingAnimation()
	{
		return false;
	}
}
