namespace SYBO.Subway
{
	public class ShaderKeywords
	{
		public static readonly ShaderKeywords VERTEX_COLORS;

		public static readonly ShaderKeywords DISPLACEMENT;

		public static readonly ShaderKeywords REFLECTIONS;

		public static readonly ShaderKeywords TINT;

		public static readonly ShaderKeywords SCROLL;

		public static readonly ShaderKeywords RIM;

		public static readonly ShaderKeywords OFFSET;

		public static readonly ShaderKeywords TEXTURE;

		public static readonly ShaderKeywords SCREENSPACE;

		public static readonly ShaderKeywords FOG_MULTIPLIER;

		public static readonly ShaderKeywords MULTIPLIER_ENABLED;

		public static readonly ShaderKeywords ALTERNATE_COLORS_ENABLED;

		public static readonly ShaderKeywords NORMAL_OUTLINE_ENABLED;

		public static readonly ShaderKeywords COLOR_MODE_FULL;

		public static readonly ShaderKeywords COLOR_MODE_GRADIENT;

		public static readonly ShaderKeywords COLOR_MODE_VERTEX_COLOR;

		public static readonly ShaderKeywords FADE_MODE_ALPHA;

		public static readonly ShaderKeywords FADE_MODE_ADDITIVE;

		public static readonly ShaderKeywords FADE_MODE_MULTIPLY;

		public readonly string keyword;

		public readonly int keyNumber;

		public static readonly ShaderKeywords[] All;

		private ShaderKeywords(string keyword, string keyNumber)
		{
		}
	}
}
