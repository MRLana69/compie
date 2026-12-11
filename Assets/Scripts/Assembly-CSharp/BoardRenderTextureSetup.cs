using System;
using System.Collections.Generic;
using Info;
using UI;
using UI.RenderTexture;
using UnityEngine;

[Serializable]
public class BoardRenderTextureSetup : RenderTextureSetupBase
{
	[Serializable]
	public abstract class EventModelInfo
	{
		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;

		public bool useWideCellSettings;

		public Vector3 secondaryPosition;

		public Vector3 secondaryRotation;

		public Vector3 secondaryScale;

		public virtual RenderTextureObject GetRenderTextureObject(bool isWideContainer = false)
		{
			return null;
		}

		public abstract GameObject GetPrefab();
	}

	[Serializable]
	public class EventModelBoard : EventModelInfo
	{
		public Boards.BoardId boardID;

		public AnimationClip animationClip;

		public override RenderTextureObject GetRenderTextureObject(bool isWideContainer = false)
		{
			return null;
		}

		public override GameObject GetPrefab()
		{
			return null;
		}
	}

	private bool _showBoardAbilities;

	private HoverboardBundle _boardBundle;

	private GameObject _boardParent;

	public void Setup(bool showBoardAbilities, UITexture texture, List<RenderTextureObject> renderTextureObjects, CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
	}

	protected override void OnSetup()
	{
	}
}
