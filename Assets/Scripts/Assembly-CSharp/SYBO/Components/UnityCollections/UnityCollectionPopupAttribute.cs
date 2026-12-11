using System;
using UnityEngine;

namespace SYBO.Components.UnityCollections
{
	public class UnityCollectionPopupAttribute : PropertyAttribute
	{
		private Type _unityCollectionType;

		private string _unityCollectionName;

		private string _parentfolder;

		private bool _includeNullAsset;

		public Type UnityCollectionType => null;

		public string UnityCollectionName => null;

		public string Parentfolder => null;

		public bool IncludeNullAsset => false;

		public UnityCollectionPopupAttribute(Type unityCollectionType, string unityCollectionName)
		{
		}

		public UnityCollectionPopupAttribute(Type unityCollectionType, string unityCollectionName, string parentfolder)
		{
		}

		public UnityCollectionPopupAttribute(Type unityCollectionType, string unityCollectionName, bool includeNullAsset)
		{
		}

		public UnityCollectionPopupAttribute(Type unityCollectionType, string unityCollectionName, bool includeNullAsset, string parentfolder)
		{
		}

		public UnityEngine.Object GetLoader()
		{
			return null;
		}
	}
}
