using UnityEngine;

public class CharacterScaler : MonoBehaviour
{
	public enum ScaleAnchorType
	{
		CharacterAnchor = 0,
		GameOverAnchor = 1,
		TutorialPupupAnchor = 2,
		CelebrationPopupAnchor = 3,
		LimitedBoardBundlePopupAnchor = 4,
		BirthdayAnchor = 5,
		BoardPromotionPopupAnchor = 6,
		LimitedCharacterBundlePopup = 7
	}

	[SerializeField]
	public bool lookAtCamera;

	[SerializeField]
	private Camera _camera;

	[SerializeField]
	private ScaleAnchorType _anchorType;

	private float _posX;

	private float _posY;

	private float _scaleMultiplierForRotation;

	private float _scaleFactor;

	private float _scaleDelta;

	private float _gameOverScreenOffset;

	private const float STANDARD_ASPECT_RATIO = 1.5f;

	private UIRoot _root;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void GameOverScreenChanged(float offset)
	{
	}

	private void Update()
	{
	}

	private void SetScreenRelatedSettings()
	{
	}

	private void ScaleCharacter()
	{
	}

	private void RotateCharacter()
	{
	}

	private void PositionCharacter()
	{
	}
}
