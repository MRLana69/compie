using System.Collections.Generic;
using UI.Generic.Layout;
using UnityEngine;

public class TutorialMultilineLabelsHelper : MonoBehaviour
{
	[SerializeField]
	private UILabel _label1Title;

	[SerializeField]
	private UILabel _label1Subtitle;

	[SerializeField]
	private UILabel _label2Title;

	[SerializeField]
	private UILabel _label2Subtitle;

	[SerializeField]
	private UILabel _label3Title;

	[SerializeField]
	private UILabel _label3Subtitle;

	[SerializeField]
	private VerticalLayout _verticalLayout;

	private static readonly Vector3 _defaultPosition;

	private const int DEFAULT_FONT_SIZE_TITLE = 20;

	private const int DEFAULT_FONT_SIZE_SUBTITLE = 16;

	public static TutorialMultilineLabelsHelper AddToGameObject(GameObject go, GameObject prefab, Vector3? position = null)
	{
		return null;
	}

	public void SetupPosition(Vector3 position)
	{
	}

	public void SetText(string line1, string line2, string line3, string line4, string line5, string line6)
	{
	}

	private void AdjustFontSizes()
	{
	}

	private void SetFontSizes(IEnumerable<UILabel> labels, int fontSize)
	{
	}
}
