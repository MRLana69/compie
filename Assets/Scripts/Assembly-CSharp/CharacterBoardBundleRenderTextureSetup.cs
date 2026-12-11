using System.Collections.Generic;
using SYBO.Subway.Info;
using UI;
using UI.RenderTexture;

public class CharacterBoardBundleRenderTextureSetup : RenderTextureSetupBase
{
	private List<Characters.CharacterId> _characterIds;

	public void Setup(List<Characters.CharacterId> characterIds, UITexture texture, List<RenderTextureObject> renderTextureObjects, CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
	}

	protected override void OnSetup()
	{
	}
}
