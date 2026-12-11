using UnityEngine;

public class RankHeader : MonoBehaviour
{
	[SerializeField]
	private UILabel _title;

	[SerializeField]
	private UILabel _best;

	[SerializeField]
	private UILabel _rankMedal;

	[SerializeField]
	private UISprite _background;

	[SerializeField]
	private UISprite _backgroundCorners;

	public void InitHeader(int rank, int bestScore)
	{
	}

	private void SetTextAndColors(int rank, int score)
	{
	}

	private void SetColors(Color titleColor, Color shadowColor, Color backgroundColor)
	{
	}
}
