using System;
using SYBO.Common.Visuals;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class FlyingBirdCharacterTrigger : CharacterCollisionTrigger
	{
		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		private MeshMorpher _meshMorpher;

		[SerializeField]
		private Animation _animation;

		private bool _setDirection;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void FlyingBirdCharacterTrigger_OnCharacterEnter(object sender, EventArgs e)
		{
		}
	}
}
