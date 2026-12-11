using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MysteryPowerupTextWidget : MonoBehaviour
	{
		private const string DoubleJumpKey = "ui.mysteryPowerup.doubleJump";

		private const string ScoreMultiplierKey = "ui.mysteryPowerup.plusMultiplier";

		private const string DoubleCoinsKey = "ui.mysteryPowerup.doubleCoins";

		private const string RandomBoardKey = "ui.mysteryPowerup.randomBoard";

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private float _fadeTime;

		[SerializeField]
		private float _fadeWait;

		[SerializeField]
		private FadingText _fadingText;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void DoubleJump()
		{
		}

		private void ScoreMultiplier()
		{
		}

		private void DoubleCoins()
		{
		}

		private void RandomBoard()
		{
		}

		private void ShowText(string textKey)
		{
		}
	}
}
