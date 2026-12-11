using System.Collections.Generic;

namespace SYBO.Subway
{
	public interface IAnimationConstraintProvider
	{
		List<string> Animations { get; }

		List<AnimationConstraint> Constraints { get; }
	}
}
