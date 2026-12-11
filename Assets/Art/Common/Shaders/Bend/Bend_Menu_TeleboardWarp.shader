Shader "SYBO/Bend/Legacy/Menu_TeleboardWarp" {
	Properties {
		_Texture ("Texture", 2D) = "white" {}
		_Color0 ("Color 0", Vector) = (1,1,1,1)
		_Innter_Intensity ("Innter_Intensity", Range(0, 5)) = 5
		_Outer_Intensity ("Outer_Intensity", Range(0, 1)) = 1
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
	//CustomEditor "ASEMaterialInspector"
}