using UnityEngine;

public class UIScaleDown3dModels : MonoBehaviour
{
	public enum ScaleAnchorType
	{
		CharacterAnchor = 0,
		GameOverAnchor = 1,
		TutorialPupupAnchor = 2
	}

	public ScaleAnchorType anchorType;

	private void OnEnable()
	{
	}
}
