using UnityEngine;

namespace UI.Generic.Layout
{
	[ExecuteInEditMode]
	public class TableLayout : Layout
	{
		[SerializeField]
		private UIWidget _contentArea;

		[SerializeField]
		private float _horizontalPadding;

		[SerializeField]
		private float _verticalPadding;

		[SerializeField]
		private bool _fillVertically;

		protected override void Align_Internal()
		{
		}
	}
}
