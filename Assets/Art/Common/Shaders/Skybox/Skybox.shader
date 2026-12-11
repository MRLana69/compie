Shader "SYBO/Skybox" {
	Properties {
		[Header(Flags for what is enabled in the shader)] [Toggle(TEXTURE_ENABLED)] _HasTexture ("Texture Enabled", Float) = 0
		[Toggle(SCREENSPACE_ENABLED)] _HasScreenSpace ("Screen Space Enabled", Float) = 0
		[Space(25)] _TopColor ("Gradient Top", Vector) = (1,1,1,1)
		_BottomColor ("Gradient Bottom", Vector) = (1,1,1,1)
		_Multiplier ("Multiplier", Float) = 1
		_Power ("Power", Float) = 1
		[NoScaleOffset] _MainTex ("Texture", 2D) = "white" {}
		_TextScale ("Texture Scale", Float) = 1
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
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
	//CustomEditor "SYBO.Common.MaterialInspector.SkyboxMaterialInspector"
}