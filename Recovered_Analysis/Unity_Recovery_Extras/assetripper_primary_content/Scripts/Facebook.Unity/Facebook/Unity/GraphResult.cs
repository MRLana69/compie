using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity;

internal class GraphResult : ResultBase, IGraphResult, IResult
{
	private IList<object> ResultList { set; }

	private Texture2D Texture { set; }

	internal GraphResult(WWW result)
		: base(null)
	{
	}

	private void Init(string rawResult)
	{
	}
}
