using System.Collections.Generic;

namespace SYBO.Subway
{
	public interface IModelOffsetProvider
	{
		List<MenuModelTransformOffset> Offsets { get; }
	}
}
