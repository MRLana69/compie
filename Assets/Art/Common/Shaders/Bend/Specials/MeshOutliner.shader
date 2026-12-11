Shader "SYBO/Bend/Specials/MeshOutliner" {
	Properties {
		[Header(Flags for what is enabled in the shader)] [Toggle(OFFSET_ENABLED)] _HasOffset ("Texture Offset Enabled", Float) = 0
		[Toggle(NORMAL_OUTLINE_ENABLED)] _HasNormalOutline ("Outline from normals", Float) = 0
		[KeywordEnum(Off, Alpha, Additive_Screen, Multiply)] FADE_MODE ("Fade mode", Float) = 0
		[Header(Instance parameters)] _MainTex ("Texture", 2D) = "white" {}
		_OutlineWidth ("Outline Width", Range(0, 5)) = 0.1
		_OutlineColor ("Outline Color", Vector) = (0,0,0,1)
		[Space(25)] [Header(Blendmodes)] [Enum(UnityEngine.Rendering.BlendMode)] _SrcMode ("SrcMode", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _DstMode ("DstMode", Float) = 0
		[Enum(UnityEngine.Rendering.CullMode)] _CullMode ("Cull Mode", Float) = 2
		[Enum(Off,0,On,1)] _ZWrite ("Depth Write", Float) = 1
		[Enum(Less,0,Greater,1,LEqual,2,GEqual,3,Equal,4,NotEqual,5,Always,6)] _ZTest ("Depth Test", Float) = 2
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
	//CustomEditor "SYBO.Common.MaterialInspector.MeshOutlineMaterialInspector"
}