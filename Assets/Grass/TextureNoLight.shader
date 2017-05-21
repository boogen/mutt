// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

// Shader created with Shader Forge v1.26 
// Shader Forge (c) Neat Corporation / Joachim Holmer - http://www.acegikmo.com/shaderforge/
// Note: Manually altering this data may prevent you from opening it in Shader Forge
/*SF_DATA;ver:1.26;sub:START;pass:START;ps:flbk:,iptp:0,cusa:False,bamd:1,lico:1,lgpr:1,limd:0,spmd:1,trmd:0,grmd:0,uamb:True,mssp:True,bkdf:False,hqlp:False,rprd:False,enco:False,rmgx:True,rpth:0,vtps:0,hqsc:True,nrmq:1,nrsp:0,vomd:0,spxs:False,tesm:0,olmd:1,culm:2,bsrc:0,bdst:1,dpts:2,wrdp:True,dith:0,rfrpo:True,rfrpn:Refraction,coma:15,ufog:False,aust:False,igpj:False,qofs:101,qpre:1,rntp:1,fgom:False,fgoc:False,fgod:False,fgor:False,fgmd:0,fgcr:0.5,fgcg:0.5,fgcb:0.5,fgca:1,fgde:0.01,fgrn:0,fgrf:300,stcl:False,stva:128,stmr:255,stmw:255,stcp:6,stps:0,stfa:0,stfz:0,ofsf:0,ofsu:0,f2p0:False,fnsp:False,fnfb:False;n:type:ShaderForge.SFN_Final,id:3138,x:33250,y:32632,varname:node_3138,prsc:2|emission-9638-RGB,voffset-2865-OUT;n:type:ShaderForge.SFN_Tex2d,id:9638,x:32444,y:32697,ptovrint:False,ptlb:Texture,ptin:_Texture,varname:node_9638,prsc:2,glob:False,taghide:False,taghdr:False,tagprd:False,tagnsco:False,tagnrm:False,ntxv:0,isnm:False;n:type:ShaderForge.SFN_Sin,id:5886,x:31672,y:33196,varname:node_5886,prsc:2|IN-6988-T;n:type:ShaderForge.SFN_Time,id:6988,x:31481,y:33176,varname:node_6988,prsc:2;n:type:ShaderForge.SFN_VertexColor,id:8431,x:31580,y:32652,varname:node_8431,prsc:2;n:type:ShaderForge.SFN_Multiply,id:4738,x:31841,y:33180,varname:node_4738,prsc:2|A-8431-R,B-5886-OUT;n:type:ShaderForge.SFN_Add,id:7259,x:32073,y:33180,varname:node_7259,prsc:2|A-4738-OUT,B-2247-OUT;n:type:ShaderForge.SFN_Vector1,id:2247,x:31834,y:33505,varname:node_2247,prsc:2,v1:1;n:type:ShaderForge.SFN_Multiply,id:6313,x:32266,y:33325,varname:node_6313,prsc:2|A-7259-OUT,B-7259-OUT;n:type:ShaderForge.SFN_Multiply,id:6137,x:32497,y:33180,varname:node_6137,prsc:2|A-6313-OUT,B-6313-OUT;n:type:ShaderForge.SFN_Subtract,id:5000,x:32716,y:33265,varname:node_5000,prsc:2|A-6137-OUT,B-6313-OUT;n:type:ShaderForge.SFN_Vector3,id:2318,x:31909,y:32904,varname:node_2318,prsc:2,v1:1,v2:0,v3:0;n:type:ShaderForge.SFN_Multiply,id:8401,x:32272,y:32887,varname:node_8401,prsc:2|A-2318-OUT,B-4738-OUT;n:type:ShaderForge.SFN_Vector3,id:6265,x:32879,y:33541,varname:node_6265,prsc:2,v1:0,v2:0,v3:1;n:type:ShaderForge.SFN_Multiply,id:6731,x:32970,y:33220,varname:node_6731,prsc:2|A-5000-OUT,B-6265-OUT;n:type:ShaderForge.SFN_Add,id:2865,x:33049,y:32922,varname:node_2865,prsc:2|A-8401-OUT,B-6731-OUT;n:type:ShaderForge.SFN_Vector4Property,id:8053,x:31252,y:32924,ptovrint:False,ptlb:Wind,ptin:_Wind,varname:node_8053,prsc:2,glob:False,taghide:False,taghdr:False,tagprd:False,tagnsco:False,tagnrm:False,v1:0,v2:0,v3:0,v4:0;proporder:9638;pass:END;sub:END;*/

Shader "Shepherd/Grass" {
    Properties {
        _Texture ("Texture", 2D) = "white" {}
        _Wind ("Wind", Vector) = (1, 0, 0, 0)
        _BendScale ("BendScale", float) = 1
        _Frequency ("Frequency", float) = 4
        _LocalStrength ("Local Strength", float) = 1
        _LocalPhase ("Local Phase", float) = 3
        _LocalFreq ("Local Frequency", float) = 1
        _SpeedUp ("Speed up", float) = 1
    }
    SubShader {
        Tags {
            "Queue"="Geometry+101"
            "RenderType"="Opaque"
            "DisableBatching"="True"
        }
        Pass {
            Name "FORWARD"
            Tags {
                "LightMode"="ForwardBase"
            }
            Cull Off
            
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #define UNITY_PASS_FORWARDBASE
            #include "UnityCG.cginc"
            #pragma multi_compile_fwdbase_fullshadows
            #pragma exclude_renderers gles3 metal d3d11_9x xbox360 xboxone ps3 ps4 psp2 
            #pragma target 3.0
            uniform float4 _TimeEditor;
            uniform sampler2D _Texture; uniform float4 _Texture_ST;
            uniform float4 _Wind;
            uniform float _BendScale;

            uniform float _Frequency;
            uniform float _Speed;
            uniform float _LocalStrength;
            uniform float _LocalPhase;
            uniform float _LocalFreq;
            uniform float _SpeedUp;

   


            struct VertexInput {
                float4 vertex : POSITION;
                float2 texcoord0 : TEXCOORD0;
                float4 vertexColor : COLOR;
                float3 normal : NORMAL;
            };
            struct VertexOutput {
                float4 pos : SV_POSITION;
                float2 uv0 : TEXCOORD0;
                float4 vertexColor : COLOR;

     
            };


            VertexOutput vert (VertexInput v) {
            	float3 worldPos = mul (unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                VertexOutput o = (VertexOutput)0;
              
                o.uv0 = v.texcoord0;
                o.vertexColor = v.vertexColor;
                float4 t = _Time + _TimeEditor;
                float4 vert = v.vertex;
                float flength = length(vert.xyz);
                float globalPhase = dot(worldPos, 1);
                //local bending
                float phase =  v.vertexColor.g;
                vert.xyz += (sin( (t.g + phase * _LocalPhase + globalPhase) * _LocalFreq) + 1) / 2 * v.normal * v.vertex.z * _LocalStrength;

                float f = v.vertex.z * _BendScale;
                f += 1;
                f *= f;
                f = f * f - f;

                vert.xy += sin((t.g + globalPhase) * _Frequency * _SpeedUp) * _Wind.xy * f;
                v.vertex.xyz = normalize(vert.xyz) * flength;
               
                o.pos = mul(UNITY_MATRIX_MVP, v.vertex );
                return o;
            }
            float4 frag(VertexOutput i, float facing : VFACE) : COLOR {
 
            	float4 _Texture_var = tex2D(_Texture,TRANSFORM_TEX(i.uv0, _Texture));

            
               
                //float3 finalColor = emissive;
                return fixed4(_Texture_var.rgb, 1);
       
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
    CustomEditor "ShaderForgeMaterialInspector"
}
