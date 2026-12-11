using JetBrains.Annotations;
using UnityEngine;

namespace UI.Generic.Layout
{
	public class Layout : MonoBehaviour
	{
		public enum AlignMode
		{
			Off = 0,
			OnEnable = 1,
			OnUpdate = 2,
			OnLateUpdate = 3
		}

		[HideInInspector]
		[UsedImplicitly]
		public bool autosizeWidget;

		[HideInInspector]
		[UsedImplicitly]
		public float autosizeWidgetMargin;

		[HideInInspector]
		[UsedImplicitly]
		public float autosizeWidgetMinWidth;

		[HideInInspector]
		[UsedImplicitly]
		public UIWidget targetWidget;

		[UsedImplicitly]
		[HideInInspector]
		public bool adjustWidgetPosition;

		[UsedImplicitly]
		public AlignMode mode;

		[UsedImplicitly]
		public int padding;

		[SerializeField]
		private bool _alignNow;

		[SerializeField]
		protected bool _snapToLabelContent;

		protected UIPanel _panel;

		protected float _calculatedHeight;

		protected float _calculatedWidth;

		public float calculatedHeight => 0f;

		public float calculateWidth => 0f;

		[UsedImplicitly]
		private void Start()
		{
		}

		[UsedImplicitly]
		private void OnEnable()
		{
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		[UsedImplicitly]
		private void LateUpdate()
		{
		}

		public void Align(bool once = false)
		{
		}

		public void SetToAlignModeForSpecifiedDuration(AlignMode alignMode, float duration)
		{
		}

		protected virtual void Align_Internal()
		{
		}
	}
}
