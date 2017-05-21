// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Shader created with Shader Forge v1.26 
// Shader Forge (c) Neat Corporation / Joachim Holmer - http://www.acegikmo.com/shaderforge/
// Note: Manually altering this data may prevent you from opening it in Shader Forge
/*SF_DATA;ver:1.26;sub:START;pass:START;ps:flbk:,iptp:0,cusa:False,bamd:1,lico:0,lgpr:1,limd:1,spmd:1,trmd:0,grmd:0,uamb:True,mssp:True,bkdf:False,hqlp:False,rprd:False,enco:False,rmgx:True,rpth:0,vtps:0,hqsc:True,nrmq:1,nrsp:0,vomd:0,spxs:False,tesm:0,olmd:1,culm:0,bsrc:0,bdst:1,dpts:2,wrdp:True,dith:0,rfrpo:True,rfrpn:Refraction,coma:15,ufog:True,aust:True,igpj:False,qofs:0,qpre:1,rntp:1,fgom:False,fgoc:False,fgod:False,fgor:False,fgmd:0,fgcr:0.5,fgcg:0.5,fgcb:0.5,fgca:1,fgde:0.01,fgrn:0,fgrf:300,stcl:False,stva:128,stmr:255,stmw:255,stcp:6,stps:0,stfa:0,stfz:0,ofsf:0,ofsu:0,f2p0:False,fnsp:False,fnfb:False;n:type:ShaderForge.SFN_Final,id:4013,x:33400,y:32580,varname:node_4013,prsc:2|diff-1486-OUT,voffset-2178-OUT;n:type:ShaderForge.SFN_Color,id:1304,x:32378,y:32480,ptovrint:False,ptlb:Color,ptin:_Color,varname:node_1304,prsc:2,glob:False,taghide:False,taghdr:False,tagprd:False,tagnsco:False,tagnrm:False,c1:1,c2:1,c3:1,c4:1;n:type:ShaderForge.SFN_Color,id:4391,x:32378,y:33035,ptovrint:False,ptlb:TrunkColor,ptin:_TrunkColor,varname:node_4391,prsc:2,glob:False,taghide:False,taghdr:False,tagprd:False,tagnsco:False,tagnrm:False,c1:0.5,c2:0.5,c3:0.5,c4:1;n:type:ShaderForge.SFN_VertexColor,id:2730,x:32378,y:32712,varname:node_2730,prsc:2;n:type:ShaderForge.SFN_Multiply,id:1889,x:32610,y:32712,varname:node_1889,prsc:2|A-1304-RGB,B-2730-B;n:type:ShaderForge.SFN_Add,id:1486,x:33154,y:32807,varname:node_1486,prsc:2|A-1889-OUT,B-7172-OUT;n:type:ShaderForge.SFN_Vector3,id:1687,x:32378,y:32887,varname:node_1687,prsc:2,v1:1,v2:1,v3:1;n:type:ShaderForge.SFN_Subtract,id:5635,x:32585,y:32900,varname:node_5635,prsc:2|A-1687-OUT,B-2730-B;n:type:ShaderForge.SFN_Multiply,id:7172,x:32773,y:32997,varname:node_7172,prsc:2|A-5635-OUT,B-4391-RGB;n:type:ShaderForge.SFN_Time,id:4324,x:32418,y:33221,varname:node_4324,prsc:2;n:type:ShaderForge.SFN_Sin,id:1251,x:32647,y:33196,varname:node_1251,prsc:2|IN-4324-T;n:type:ShaderForge.SFN_Vector3,id:7821,x:32816,y:33359,varname:node_7821,prsc:2,v1:0.01,v2:0,v3:0;n:type:ShaderForge.SFN_Multiply,id:2178,x:32996,y:33137,varname:node_2178,prsc:2|A-2730-R,B-1251-OUT,C-7821-OUT;proporder:1304-4391;pass:END;sub:END;*/

Shader "Shader Forge/Tree2" {
    Properties {
        _Color ("Color", Color) = (1,1,1,1)
        _TrunkColor ("TrunkColor", Color) = (0.5,0.5,0.5,1)
        _Seed ("Seed", float) = 0
        _Amplitude ("Amplitude", float) = 0.25
    }
    SubShader {
        Tags {
            "RenderType"="Opaque"
            "DisableBatching"="false"
        }
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #define UNITY_PASS_FORWARDBASE
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"
            #pragma multi_compile_fwdbase_fullshadows
            #pragma multi_compile_fog
            #pragma exclude_renderers gles3 metal d3d11_9x xbox360 xboxone ps3 ps4 psp2 
            #pragma target 3.0
            uniform float4 _LightColor0;
            uniform float4 _TimeEditor;
            uniform float4 _Color;
            uniform float4 _TrunkColor;
            uniform float _Seed;
            uniform float _Amplitude;
            struct VertexInput {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 vertexColor : COLOR;
            };
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float4 posWorld : TEXCOORD0;
                float3 normalDir : TEXCOORD1;
                float4 vertexColor : COLOR;
                LIGHTING_COORDS(2,3)
                UNITY_FOG_COORDS(4)
            };
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.vertexColor = v.vertexColor;
                o.normalDir = UnityObjectToWorldNormal(v.normal);
                float4 node_4324 = _Time + _TimeEditor;
                o.posWorld = mul(unity_ObjectToWorld, v.vertex);
                o.posWorld.xyz += (o.vertexColor.r * ( (-1 + sin(_Seed + node_4324.g)) / 2)*float3(0,0,_Amplitude));
                float3 lightColor = _LightColor0.rgb;
                o.pos = mul(UNITY_MATRIX_VP, o.posWorld );
                UNITY_TRANSFER_FOG(o,o.pos);
                TRANSFER_VERTEX_TO_FRAGMENT(o)
                return o;
            }
            float4 frag(VertexOutput i) : COLOR {
                i.normalDir = normalize(i.normalDir);
                float3 normalDirection = i.normalDir;
                float3 lightDirection = normalize(_WorldSpaceLightPos0.xyz);
                float3 lightColor = _LightColor0.rgb;
////// Lighting:
                float attenuation = LIGHT_ATTENUATION(i);
                float3 attenColor = attenuation * _LightColor0.xyz;
/////// Diffuse:
                float NdotL = max(0.0,dot( normalDirection, lightDirection ));
                float3 directDiffuse = max( 0.0, NdotL) * attenColor;
                float3 indirectDiffuse = float3(0,0,0);
                indirectDiffuse += UNITY_LIGHTMODEL_AMBIENT.rgb; // Ambient Light
                float3 diffuseColor = ((_Color.rgb*i.vertexColor.b)+((float3(1,1,1)-i.vertexColor.g)*_TrunkColor.rgb));
                float3 diffuse = (directDiffuse + indirectDiffuse) * diffuseColor;
/// Final Color:
                float3 finalColor = diffuse;
                fixed4 finalRGBA = fixed4(finalColor,1);
                UNITY_APPLY_FOG(i.fogCoord, finalRGBA);
                return finalRGBA;
            }
            ENDCG
        }
        Pass {
            Name "ShadowCaster"
            Tags {
                "LightMode"="ShadowCaster"
            }
            Offset 1, 1
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #define UNITY_PASS_SHADOWCASTER
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #pragma fragmentoption ARB_precision_hint_fastest
            #pragma multi_compile_shadowcaster
            #pragma multi_compile_fog
            #pragma exclude_renderers gles3 metal d3d11_9x xbox360 xboxone ps3 ps4 psp2 
            #pragma target 3.0
            uniform float4 _TimeEditor;
            uniform float _Seed;
            uniform float _Amplitude;
            struct VertexInput {
                float4 vertex : POSITION;
                float4 vertexColor : COLOR;
            };
            struct VertexOutput {
                V2F_SHADOW_CASTER;
                float4 vertexColor : COLOR;
            };
            VertexOutput vert (VertexInput v) {
                VertexOutput o = (VertexOutput)0;
                o.vertexColor = v.vertexColor;
                float4 node_4324 = _Time + _TimeEditor;
                float4 posWorld = mul(unity_ObjectToWorld, v.vertex);
                o.pos = mul(UNITY_MATRIX_MVP, v.vertex );
                TRANSFER_SHADOW_CASTER(o);
                posWorld.xyz += (o.vertexColor.r * ( (-1 + sin(_Seed + node_4324.g)) / 2)*float3(0,0,_Amplitude));
                o.pos = mul(UNITY_MATRIX_VP, posWorld );


                return o;
            }
            float4 frag(VertexOutput i) : COLOR {
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
    CustomEditor "ShaderForgeMaterialInspector"
}
