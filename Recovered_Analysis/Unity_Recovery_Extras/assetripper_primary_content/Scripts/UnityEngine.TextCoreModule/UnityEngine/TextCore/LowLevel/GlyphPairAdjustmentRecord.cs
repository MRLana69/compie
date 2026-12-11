using System;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct GlyphPairAdjustmentRecord
{
	[SerializeField]
	private GlyphAdjustmentRecord m_FirstAdjustmentRecord;

	[SerializeField]
	private GlyphAdjustmentRecord m_SecondAdjustmentRecord;

	[SerializeField]
	private FontFeatureLookupFlags m_FeatureLookupFlags;

	public GlyphAdjustmentRecord firstAdjustmentRecord => default;

	public GlyphAdjustmentRecord secondAdjustmentRecord => default;
}
