using UnityEngine;

namespace SYBO.Subway
{
	public class AnimatorClipsPopupAttribute : PropertyAttribute
	{
		public string AnimatorName;

		public AnimatorClipsPopupAttribute(string animatorName)
		{
		}

		public override bool Match(object obj)
		{
			return false;
		}
	}
}
