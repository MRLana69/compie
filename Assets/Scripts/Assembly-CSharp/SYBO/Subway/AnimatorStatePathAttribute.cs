using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatorStatePathAttribute : PropertyAttribute
	{
		public readonly string AnimatorName;

		public AnimatorStatePathAttribute(string animatorName)
		{
		}

		public override bool Match(object obj)
		{
			return false;
		}
	}
}
