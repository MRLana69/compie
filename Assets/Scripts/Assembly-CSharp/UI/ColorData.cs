using UnityEngine;

namespace UI
{
	public class ColorData : ScriptableObject
	{
		private static ColorData _instance;

		public Color cloud;

		public Color sky;

		public Color smurf;

		public Color push;

		public Color boston;

		public Color peacock;

		public Color ocean;

		public Color royale;

		public Color midnight;

		public Color scooter;

		public Color bulbasaur;

		public Color turquoise;

		public Color teal;

		public Color pit;

		public Color grape;

		public Color lime;

		public Color grass;

		public Color avocado;

		public Color glow;

		public Color sun;

		public Color yolk;

		public Color orange;

		public Color dutch;

		public Color fox;

		public Color ruby;

		public Color pigeon;

		public Color tuna;

		public Color storm;

		public Color oxford;

		public Color mint;

		public Color spring;

		public Color christi;

		public Color verdun;

		public Color sand;

		public Color desert;

		public Color pink;

		public Color peach;

		public Color safran;

		public Color crimson;

		public Color bordeaux;

		public Color mahogany;

		public Color sliggo;

		public Color lavender;

		public Color amethyst;

		public Color white;

		public Color lightShadow;

		public Color stroking;

		public Color chrome;

		public Color slate;

		public Color iron;

		public Color rock;

		public Color smoke;

		public Color blueBlack;

		public Color shadow;

		public Color stripeColor;

		public Color glowColor;

		public Color starParticlesColor;

		[SerializeField]
		public Color dailyLetterColorActiveShadow;

		[SerializeField]
		public Color dailyLetterColorInactive;

		[SerializeField]
		public Color dailyLetterColorInactiveShadow;

		public Color wordHuntCurrentDayGradientTop;

		public Color wordHuntCurrentDayGradientBottom;

		public Color wordHuntBubbleColor;

		public Color wordHuntBubbleShadowColor;

		public Color myTourFooterColorMain;

		public Color myTourFooterColorLight;

		public Color myTourFooterColorSelected;

		private string _swatchPath;

		public static ColorData instance => null;

		private void Save()
		{
		}

		private void SaveAsSwatch()
		{
		}

		private void AddColorToSwatch(ref string fileContent, string colorName, Color color)
		{
		}
	}
}
