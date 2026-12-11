using System;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteTransitionTrigger : MonoBehaviour, IRouteTransitionTrigger
	{
		private CharacterCollisionTrigger _characterTrigger;

		public Route TargetRoute { get; set; }

		private void Awake()
		{
		}

		private void CharacterTrigger_OnCharacterEnter(object sender, EventArgs args)
		{
		}
	}
}
