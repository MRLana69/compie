using System;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct FaceInfo
{
	[SerializeField]
	private int m_FaceIndex;

	[SerializeField]
	private string m_FamilyName;

	[SerializeField]
	private string m_StyleName;

	[SerializeField]
	private int m_PointSize;

	[SerializeField]
	private float m_Scale;

	[SerializeField]
	private float m_LineHeight;

	[SerializeField]
	private float m_AscentLine;

	[SerializeField]
	private float m_CapLine;

	[SerializeField]
	private float m_MeanLine;

	[SerializeField]
	private float m_Baseline;

	[SerializeField]
	private float m_DescentLine;

	[SerializeField]
	private float m_SuperscriptOffset;

	[SerializeField]
	private float m_SuperscriptSize;

	[SerializeField]
	private float m_SubscriptOffset;

	[SerializeField]
	private float m_SubscriptSize;

	[SerializeField]
	private float m_UnderlineOffset;

	[SerializeField]
	private float m_UnderlineThickness;

	[SerializeField]
	private float m_StrikethroughOffset;

	[SerializeField]
	private float m_StrikethroughThickness;

	[SerializeField]
	private float m_TabWidth;

	public string familyName
	{
		set
		{
		}
	}

	public string styleName
	{
		set
		{
		}
	}

	public int pointSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float scale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float lineHeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float ascentLine
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float capLine
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float meanLine
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float baseline
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float descentLine
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float superscriptOffset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float superscriptSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float subscriptOffset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float subscriptSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float underlineOffset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float underlineThickness
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float strikethroughOffset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float strikethroughThickness
	{
		set
		{
		}
	}

	public float tabWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}
}
