using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CopyRect : CacheBehavior
	{
		[SerializeField]
		private RectTransform _sourceRect;

		[SerializeField]
		private bool _copyWidth;

		[SerializeField]
		private bool _copyHeight;

		private void Update()
		{
		}
	}
}
