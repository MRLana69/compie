Shader "SYBO/Bend/Specials/Water" {
	Properties {
		[Toggle(REFLECTIONS_ENABLED)] _HasReflections ("Reflections Enabled", Float) = 0
		[Header(Instance parameters)] [NoScaleOffset] _MainTex ("Texture", 2D) = "white" {}
		[NoScaleOffset] _DisplaceTex ("Displacement Texture", 2D) = "black" {}
		_Color ("Tint", Vector) = (1,1,1,1)
		_TextureScrollSpeed ("Texture Scroll Speed", Vector) = (0,0,0,0)
		_DisplaceScrollSpeed ("Displace Scroll Speed", Vector) = (0,0,0,0)
		_DisplaceStrength ("Displace Strength", Float) = 1
		[Header(Reflection parameters)] [NoScaleOffset] _RefCube ("Reflection Cubemap", Cube) = "white" {}
		_RefColor ("Reflection Color", Vector) = (1,1,1,1)
		_RefDir ("Reflection Direction", Vector) = (1,0,0,1)
		_ReflectionDistortion ("Reflection Distortion", Float) = 1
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
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
	//CustomEditor "SYBO.Common.MaterialInspector.WaterMaterialInspector"
}