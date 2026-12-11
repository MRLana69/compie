Shader "FX/MapShineReveal" {
	Properties {
		_MaskProgress ("_MaskProgress", Range(0, 2)) = 0
		_ShineMap ("ShineMap", 2D) = "white" {}
		_TileU ("Tile U", Float) = 0
		_TileV ("Tile V", Float) = 0
		_Color ("Color", Vector) = (0.9725491,0.8901961,0.6156863,1)
		_Intensity ("Intensity", Float) = 0
		_Contrast ("Contrast", Range(1, 5)) = 0
		_IconMap ("IconMap", 2D) = "white" {}
		[HideInInspector] _texcoord ("", 2D) = "white" {}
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