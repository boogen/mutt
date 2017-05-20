// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'
// Upgrade NOTE: replaced '_World2Object' with 'unity_WorldToObject'

Shader "Toon" 
{
	Properties
	{
		_UnlitColor("Color", Color) = (0.25,0.25,0.25,1)
		_DiffuseThreshold("Lighting Threshold", Range(-1.1,1)) = 0.07
		_Mult("Shading", Range(0,1)) = 0.5
		_MainTex("Main Texture", 2D) = "Tex" {}
	}
	SubShader
	{
		Pass //Light
		{
			Tags{ "LightMode" = "ForwardBase" }
			CGPROGRAM

			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			uniform float4 _UnlitColor, _LightColor0, _MainTex_ST;
			uniform float _DiffuseThreshold, _Mult;
			uniform sampler2D _MainTex;

			struct vertexInput 
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 texcoord : TEXCOORD0;
			};

			struct vertexOutput 
			{
				float4 pos : SV_POSITION;
				float3 normalDir : TEXCOORD1;
				float4 lightDir : TEXCOORD2;
				float2 uv : TEXCOORD0;
			};

			vertexOutput vert(vertexInput input)
			{
				vertexOutput output;
				output.normalDir = normalize(mul(float4(input.normal, 0.0), unity_WorldToObject).xyz);
				float4 posWorld = mul(unity_ObjectToWorld, input.vertex);
				float3 fragmentToLightSource = (_WorldSpaceCameraPos.xyz - posWorld.xyz);
				output.lightDir = float4
				(
					normalize(lerp(_WorldSpaceLightPos0.xyz , fragmentToLightSource, _WorldSpaceLightPos0.w)),
					lerp(1.0 , 1.0 / length(fragmentToLightSource), _WorldSpaceLightPos0.w)
				);
				output.pos = mul(UNITY_MATRIX_MVP, input.vertex);
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				return output;
			}

			float4 frag(vertexOutput input) : COLOR
			{
				float nDotL = saturate(dot(input.normalDir, input.lightDir.xyz));
				float diffuseCutoff = saturate((max(_DiffuseThreshold, nDotL) - _DiffuseThreshold) * 1000);
				float3 ambientLight = lerp(diffuseCutoff, 1.0, _Mult);
				return float4(((tex2D(_MainTex, input.uv) * ambientLight) * _UnlitColor) * _LightColor0, 1.0 );
			}
			ENDCG
		}
		Pass //Cast shadows
		{
			Tags{ "LightMode" = "ShadowCaster" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_shadowcaster
			#include "UnityCG.cginc"

			struct v2f {
			V2F_SHADOW_CASTER;
			};

			v2f vert(appdata_base v)
			{
				v2f o;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
					return o;
			}

			float4 frag(v2f i) : SV_Target
			{
				SHADOW_CASTER_FRAGMENT(i)
			}
			ENDCG
		}
	}
}