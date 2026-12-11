using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CharacterEyesConfig : ScriptableObject
	{
		[SerializeField]
		private bool _forceResetSettings;

		[SerializeField]
		private EyeBlinkSettings _blinkSettings;

		[SerializeField]
		private EyeFocusSettings _focusSettings;

		public void ApplyToCharacter(CharacterGraphics graphics)
		{
		}
	}
}
