using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class GameModifier
	{
		private float _runAddition;

		private float _runMultiplication;

		private float _globalAddition;

		private float _globalMultiplication;

		public float GetModifiedValue(float input, bool global)
		{
			return 0f;
		}

		public int GetModifiedValue(int input, bool global)
		{
			return 0;
		}

		public void AddFrom(ActiveModifierEntry modifier)
		{
		}
	}
}
