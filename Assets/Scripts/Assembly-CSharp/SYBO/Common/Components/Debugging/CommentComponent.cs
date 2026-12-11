using UnityEngine;

namespace SYBO.Common.Components.Debugging
{
	public class CommentComponent : MonoBehaviour
	{
		[TextArea]
		public string Comment;

		[HideInInspector]
		private bool _isCommentEditableInInspector;

		public bool IsCommentEditableInInspector
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected void Reset()
		{
		}
	}
}
