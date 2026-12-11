using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic.Layout
{
	[ExecuteInEditMode]
	public class VerticalLayout : Layout
	{
		[UsedImplicitly]
		public VerticalAlignment alignment;

		protected override void Align_Internal()
		{
		}
	}
}
