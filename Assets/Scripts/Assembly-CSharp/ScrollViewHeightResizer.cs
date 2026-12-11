using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ScrollViewHeightResizer : MonoBehaviour
{
	[SerializeField]
	private GameObject _scrollBar;

	[SerializeField]
	private GameObject _scrollCollider;

	[SerializeField]
	private UIPanel _scrollPanel;

	[SerializeField]
	private GameObject _grid;

	[SerializeField]
	private float _staticObjectsHeight;

	[SerializeField]
	private float _centerOffset;

	[SerializeField]
	private float _topStaticObjectsHeight;

	[SerializeField]
	private bool _addTopCollider;

	[SerializeField]
	private bool _addBottomcollider;

	[SerializeField]
	private float _zDepth;

	private bool isCalculated;

	private UITable _table;

	[SerializeField]
	private bool rearrange;

	[CompilerGenerated]
	private Action m_onRearrangedScrollView;

	public float staticObjectsHeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float topStaticObjectsHeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector4 clipping => default;

	public float Height
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 scrollPanelPosition => default;

	public event Action onRearrangedScrollView
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Update()
	{
	}

	private void Start()
	{
	}

	public void RearrangeWidgets()
	{
	}

	private void AddColliders()
	{
	}
}
