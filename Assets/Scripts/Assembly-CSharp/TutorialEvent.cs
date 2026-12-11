using System.Collections;
using JetBrains.Annotations;
using SYBO.Subway;
using SYBO.Subway.Characters;
using UnityEngine;

public class TutorialEvent : MonoBehaviour
{
	public enum TutorialText
	{
		None = 0,
		FreshMoves = 1,
		YouRock = 2
	}

	public enum TutorialAction
	{
		ShowArrow = 0,
		ShowHoverboardClickAnimation = 1,
		ShowText = 2
	}

	private Game game;

	[SerializeField]
	private TutorialAction _tutorialAction;

	[SerializeField]
	private TutorialText tutorialText;

	[SerializeField]
	private float direction;

	[SerializeField]
	private float time;

	[SerializeField]
	private bool endTutorial;

	[SerializeField]
	private bool allowHoverboard;

	private Hoverboard hoverboard;

	private Character character;

	private bool _initialized;

	private GameObject _mesh;

	private GameObject mesh => null;

	[UsedImplicitly]
	private bool IsTutorialActionEqualToShowText()
	{
		return false;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private IEnumerator ShowArrow()
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void OnTriggerExit(Collider collider)
	{
	}

	private void ExecuteTutorialAction()
	{
	}

	private string GetStringForTutorial()
	{
		return null;
	}
}
