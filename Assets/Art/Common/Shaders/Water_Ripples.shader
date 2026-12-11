Shader "SYBO/Bend/Legacy/Water_Ripples" {
	Properties {
		_MainTexture ("Main Texture", 2D) = "white" {}
		_MainTexturePannerSpeed ("Main Texture Panner Speed", Vector) = (1,1,0,0)
		_MainTexturePannerTime ("Main Texture Panner Time", Range(0, 3)) = 0.415877
		_2ndTexture ("2nd Texture", 2D) = "white" {}
		_2ndTextureOpacity ("2nd Texture Opacity", Range(0, 1)) = 0.5699044
		_2ndTextureSpeed ("2nd Texture Speed", Vector) = (1,1,0,0)
		_2ndTexturePannerTime ("2nd Texture Panner Time", Range(0, 3)) = 0.415877
		_TextureColor ("Texture Color", Vector) = (0,0,0,0)
		_MainOpacity ("Main Opacity", 2D) = "white" {}
		_MainOpacityColor ("Main Opacity Color", Vector) = (0,0,0,0)
		_MainOpacityColorIntensity ("Main Opacity Color Intensity", Range(0, 1)) = 0
		_MainOpacitySpeed ("Main Opacity Speed", Vector) = (1,1,0,0)
		_MainOpacityTime ("Main Opacity Time", Range(0, 3)) = 0.415877
		_2ndOpacity ("2nd Opacity", 2D) = "white" {}
		_2ndOpacityColor ("2nd Opacity Color", Vector) = (0,0,0,0)
		_2ndOpacityColorIntensity ("2nd Opacity Color Intensity", Range(0, 1)) = 0
		_2ndOpacityPanSpeed ("2nd Opacity Pan Speed", Vector) = (1,1,0,0)
		_2ndOpacityPanTime ("2nd Opacity Pan Time", Range(0, 3)) = 0.415877
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	//CustomEditor "ASEMaterialInspector"
}