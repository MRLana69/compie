Shader "SYBO/Bend/Legacy/Panning Double Alpha" {
	Properties {
		_Texture ("Texture", 2D) = "white" {}
		_ColorMultiplier ("Color Multiplier", Float) = 1
		_Color ("Tint", Vector) = (1,1,1,1)
		_MainTexturePannerSpeed ("Texture Panner Speed", Vector) = (0,0,0,0)
		_MainTexturePannerTime ("Texture Panner Time", Range(0, 3)) = 0
		_TexOverlay ("Texture Overlay", 2D) = "white" {}
		_AlphaTex ("Alpha Texture", 2D) = "white" {}
		_AlphaColorIntensity ("Alpha Color Intensity", Float) = 1
		_AlphaPannerSpeed ("Alpha Panner Speed", Vector) = (0,0,0,0)
		_AlphaPannerTime ("Alpha Panner Time", Range(0, 3)) = 0
		_AlphaOpacity ("Alpha Opacity", 2D) = "white" {}
		[HideInInspector] _SrcMode ("SrcMode", Float) = 5
		[HideInInspector] _DstMode ("DstMode", Float) = 10
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	//CustomEditor "SYBO.Common.MaterialInspector.BaseMaterialInspector"
}