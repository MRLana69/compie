using UnityEngine;

namespace WeeklyHunt
{
	public class WeeklyHuntColorImporterSettings : ScriptableObject
	{
		public Texture2D salesTexture;

		public Texture2D huntTexture;

		public Vector2[] salesPixelSamplers;

		public Vector2[] huntPixelSamplers;

		public Color32[] miscColors;

		public Color32[] salesColors;

		public Color32[] huntColors;
	}
}
