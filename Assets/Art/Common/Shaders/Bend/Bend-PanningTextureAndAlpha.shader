Shader "SYBO/Bend/Legacy/Texture And Double Alpha" {
	Properties {
		_MainTexture ("Texture", 2D) = "white" {}
		_ColorMultiplier ("Color Multiplier", Float) = 1
		_MainTexturePannerSpeed ("Texture Panner Speed", Vector) = (0,0,0,0)
		_MainTexturePannerTime ("Texture Panner Time", Range(0, 3)) = 0
		_StaticAlphaTex ("Static Alpha", 2D) = "white" {}
		_AlphaTex ("Alpha Texture", 2D) = "white" {}
		_AlphaPannerSpeed ("Alpha Panner Speed", Vector) = (0,0,0,0)
		_AlphaPannerTime ("Alpha Panner Time", Range(0, 3)) = 0
		[HideInInspector] _SrcMode ("SrcMode", Float) = 5
		[HideInInspector] _DstMode ("DstMode", Float) = 10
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
	//CustomEditor "SYBO.Common.MaterialInspector.BaseMaterialInspector"
}