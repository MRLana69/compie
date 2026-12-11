using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic.Layout
{
	[ExecuteInEditMode]
	public class HorizontalLayout : Layout
	{
		[UsedImplicitly]
		public HorizontalAlignment alignment;

		protected override void Align_Internal()
		{
		}
	}
}
