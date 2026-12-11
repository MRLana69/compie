using System;
using Info;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	[Serializable]
	public class MultiBoardBundlePromotionEntry
	{
		[SerializeField]
		private Boards.BoardId _boardId;

		[SerializeField]
		private Color _backgroundColorTop;

		[SerializeField]
		private Color _backgroundColorBottom;

		[SerializeField]
		private Color _backdropColor;

		[SerializeField]
		private Color _strokeColor;

		[SerializeField]
		private Color _beamColor;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _titleColor;

		[SerializeField]
		private Vector3 _boardPosition;

		[SerializeField]
		private Vector3 _boardRotation;

		[SerializeField]
		private float _boardScale;

		[SerializeField]
		private AnimationClip _animationClip;

		public Boards.BoardId BoardId => Boards.BoardId.normal;

		public Color BackgroundColorTop => default;

		public Color BackgroundColorBottom => default;

		public Color BackdropColor => default;

		public Color StrokeColor => default;

		public Color BeamColor => default;

		public Color FlashColor => default;

		public Vector3 BoardPosition => default;

		public Vector3 BoardRotation => default;

		public Vector3 BoardScale => default;

		public AnimationClip AnimationClip => null;

		public Color TitleColor => default;
	}
}
