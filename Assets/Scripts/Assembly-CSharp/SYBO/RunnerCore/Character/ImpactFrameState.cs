using System;
using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[Serializable]
	public struct ImpactFrameState
	{
		public Vector3 ImpactVelocity;

		public bool Frontal;

		public Block FrontalBlock;

		public IEntityProvider FrontalEntity;

		public EntityType FrontalEntityType;

		public FrontalImpactOffset FrontalOffset;

		public bool LowerFrontal;

		public float LowerFrontalTargetRootY;

		public EntityType LowerFrontalEntityType;

		public bool UpperFrontal;

		public bool LowerSide;

		public bool Left;

		public bool Right;

		public float SideImpactY;

		public Block SideBlock;

		public IEntityProvider SideEntity;

		public EntityType SideEntityType;

		public SideImpactDepth SideDepth;

		public bool Bottom;

		public Block BottomBlock;

		public EntityType BottomEntityType;

		public bool Side => false;
	}
}
