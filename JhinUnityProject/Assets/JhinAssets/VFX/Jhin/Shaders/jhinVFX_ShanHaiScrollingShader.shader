// Upgrade NOTE: upgraded instancing buffer 'SeroRoninVFXjhinVFX_ShanHaiScrollingShader' to new syntax.

// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "SeroRonin/VFX/jhinVFX_ShanHaiScrollingShader"
{
	Properties
	{
		_TextureMask("Texture Mask", 2D) = "white" {}
		_ScrollTexture("ScrollTexture", 2D) = "white" {}
		_RScrollSpeed("R Scroll Speed", Vector) = (0,0,0,0)
		_GScrollSpeed("G Scroll Speed", Vector) = (0,0,0,0)
		_RRotation("R Rotation", Float) = -0.9
		_GRotation("G Rotation", Float) = -0.9
		_ROffset("R Offset", Vector) = (0.63,0,0,0)
		_GOffset("G Offset", Vector) = (0.63,0,0,0)
		_RScale("R  Scale", Vector) = (0,0,0,0)
		_GScale("G  Scale", Vector) = (0,0,0,0)
		_OpacityMult("Opacity Mult", Range( 0 , 1)) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Overlay"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" }
		Cull Off
		Blend SrcAlpha OneMinusSrcAlpha
		BlendOp Max
		CGINCLUDE
		#include "UnityShaderVariables.cginc"
		#include "UnityPBSLighting.cginc"
		#include "Lighting.cginc"
		#pragma target 3.5
		#pragma multi_compile_instancing
		struct Input
		{
			float2 uv_texcoord;
		};

		uniform sampler2D _TextureMask;
		uniform sampler2D _ScrollTexture;

		UNITY_INSTANCING_BUFFER_START(SeroRoninVFXjhinVFX_ShanHaiScrollingShader)
			UNITY_DEFINE_INSTANCED_PROP(float4, _TextureMask_ST)
#define _TextureMask_ST_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _GScrollSpeed)
#define _GScrollSpeed_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _GScale)
#define _GScale_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _GOffset)
#define _GOffset_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _RScrollSpeed)
#define _RScrollSpeed_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _RScale)
#define _RScale_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _ROffset)
#define _ROffset_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float, _GRotation)
#define _GRotation_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float, _RRotation)
#define _RRotation_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
			UNITY_DEFINE_INSTANCED_PROP(float, _OpacityMult)
#define _OpacityMult_arr SeroRoninVFXjhinVFX_ShanHaiScrollingShader
		UNITY_INSTANCING_BUFFER_END(SeroRoninVFXjhinVFX_ShanHaiScrollingShader)

		void surf( Input i , inout SurfaceOutput o )
		{
			float4 _TextureMask_ST_Instance = UNITY_ACCESS_INSTANCED_PROP(_TextureMask_ST_arr, _TextureMask_ST);
			float2 uv_TextureMask = i.uv_texcoord * _TextureMask_ST_Instance.xy + _TextureMask_ST_Instance.zw;
			float4 tex2DNode256 = tex2D( _TextureMask, uv_TextureMask );
			float2 _GScrollSpeed_Instance = UNITY_ACCESS_INSTANCED_PROP(_GScrollSpeed_arr, _GScrollSpeed);
			float2 _GScale_Instance = UNITY_ACCESS_INSTANCED_PROP(_GScale_arr, _GScale);
			float2 _GOffset_Instance = UNITY_ACCESS_INSTANCED_PROP(_GOffset_arr, _GOffset);
			float _GRotation_Instance = UNITY_ACCESS_INSTANCED_PROP(_GRotation_arr, _GRotation);
			float cos281 = cos( _GRotation_Instance );
			float sin281 = sin( _GRotation_Instance );
			float2 rotator281 = mul( ( ( i.uv_texcoord * _GScale_Instance ) + _GOffset_Instance ) - float2( 0,0 ) , float2x2( cos281 , -sin281 , sin281 , cos281 )) + float2( 0,0 );
			float2 panner282 = ( _Time.y * _GScrollSpeed_Instance + rotator281);
			float2 _RScrollSpeed_Instance = UNITY_ACCESS_INSTANCED_PROP(_RScrollSpeed_arr, _RScrollSpeed);
			float2 _RScale_Instance = UNITY_ACCESS_INSTANCED_PROP(_RScale_arr, _RScale);
			float2 _ROffset_Instance = UNITY_ACCESS_INSTANCED_PROP(_ROffset_arr, _ROffset);
			float _RRotation_Instance = UNITY_ACCESS_INSTANCED_PROP(_RRotation_arr, _RRotation);
			float cos264 = cos( _RRotation_Instance );
			float sin264 = sin( _RRotation_Instance );
			float2 rotator264 = mul( ( ( i.uv_texcoord * _RScale_Instance ) + _ROffset_Instance ) - float2( 0,0 ) , float2x2( cos264 , -sin264 , sin264 , cos264 )) + float2( 0,0 );
			float2 panner258 = ( _Time.y * _RScrollSpeed_Instance + rotator264);
			o.Albedo = ( ( tex2DNode256.g * tex2D( _ScrollTexture, panner282 ) ) + ( tex2DNode256.r * tex2D( _ScrollTexture, panner258 ) ) ).rgb;
			float _OpacityMult_Instance = UNITY_ACCESS_INSTANCED_PROP(_OpacityMult_arr, _OpacityMult);
			o.Alpha = ( ( tex2DNode256.r + tex2DNode256.g ) * _OpacityMult_Instance );
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Lambert keepalpha fullforwardshadows 

		ENDCG
		Pass
		{
			Name "ShadowCaster"
			Tags{ "LightMode" = "ShadowCaster" }
			ZWrite On
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.5
			#pragma multi_compile_shadowcaster
			#pragma multi_compile UNITY_PASS_SHADOWCASTER
			#pragma skip_variants FOG_LINEAR FOG_EXP FOG_EXP2
			#include "HLSLSupport.cginc"
			#if ( SHADER_API_D3D11 || SHADER_API_GLCORE || SHADER_API_GLES || SHADER_API_GLES3 || SHADER_API_METAL || SHADER_API_VULKAN )
				#define CAN_SKIP_VPOS
			#endif
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "UnityPBSLighting.cginc"
			sampler3D _DitherMaskLOD;
			struct v2f
			{
				V2F_SHADOW_CASTER;
				float2 customPack1 : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};
			v2f vert( appdata_full v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_INITIALIZE_OUTPUT( v2f, o );
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( o );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				Input customInputData;
				float3 worldPos = mul( unity_ObjectToWorld, v.vertex ).xyz;
				half3 worldNormal = UnityObjectToWorldNormal( v.normal );
				o.customPack1.xy = customInputData.uv_texcoord;
				o.customPack1.xy = v.texcoord;
				o.worldPos = worldPos;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET( o )
				return o;
			}
			half4 frag( v2f IN
			#if !defined( CAN_SKIP_VPOS )
			, UNITY_VPOS_TYPE vpos : VPOS
			#endif
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				Input surfIN;
				UNITY_INITIALIZE_OUTPUT( Input, surfIN );
				surfIN.uv_texcoord = IN.customPack1.xy;
				float3 worldPos = IN.worldPos;
				half3 worldViewDir = normalize( UnityWorldSpaceViewDir( worldPos ) );
				SurfaceOutput o;
				UNITY_INITIALIZE_OUTPUT( SurfaceOutput, o )
				surf( surfIN, o );
				#if defined( CAN_SKIP_VPOS )
				float2 vpos = IN.pos;
				#endif
				half alphaRef = tex3D( _DitherMaskLOD, float3( vpos.xy * 0.25, o.Alpha * 0.9375 ) ).a;
				clip( alphaRef - 0.01 );
				SHADOW_CASTER_FRAGMENT( IN )
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=18935
985;73;973;911;1255.166;387.1931;1.97824;True;False
Node;AmplifyShaderEditor.TextureCoordinatesNode;259;-896,768;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector2Node;274;-832,384;Inherit;False;InstancedProperty;_GScale;G  Scale;10;0;Create;True;0;0;0;False;0;False;0,0;3.2,3.2;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;270;-832,896;Inherit;False;InstancedProperty;_RScale;R  Scale;9;0;Create;True;0;0;0;False;0;False;0,0;3,3;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.TextureCoordinatesNode;273;-896,256;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;269;-640,768;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;275;-640,256;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.Vector2Node;276;-640,384;Inherit;False;InstancedProperty;_GOffset;G Offset;8;0;Create;True;0;0;0;False;0;False;0.63,0;0.01,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;268;-640,896;Inherit;False;InstancedProperty;_ROffset;R Offset;7;0;Create;True;0;0;0;False;0;False;0.63,0;-0.24,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleAddOpNode;277;-448,256;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.RangedFloatNode;278;-448,384;Inherit;False;InstancedProperty;_GRotation;G Rotation;6;0;Create;True;0;0;0;False;0;False;-0.9;-0.84;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;266;-448,896;Inherit;False;InstancedProperty;_RRotation;R Rotation;5;0;Create;True;0;0;0;False;0;False;-0.9;-0.9;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;267;-448,768;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.RotatorNode;264;-288,768;Inherit;False;3;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;2;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SimpleTimeNode;279;-288,512;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.RotatorNode;281;-288,256;Inherit;False;3;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;2;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.Vector2Node;280;-288,384;Inherit;False;InstancedProperty;_GScrollSpeed;G Scroll Speed;4;0;Create;True;0;0;0;True;0;False;0,0;0.065,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleTimeNode;261;-288,1024;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;260;-288,896;Inherit;False;InstancedProperty;_RScrollSpeed;R Scroll Speed;3;0;Create;True;0;0;0;True;0;False;0,0;0.1,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.PannerNode;282;-64,256;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;1,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.PannerNode;258;-64,768;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;1,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.TexturePropertyNode;255;128,512;Inherit;True;Property;_ScrollTexture;ScrollTexture;1;0;Create;True;0;0;0;False;0;False;35724f36254d945468d2e8110ff99aea;35724f36254d945468d2e8110ff99aea;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.SamplerNode;272;128,256;Inherit;True;Property;_TextureSample2;Texture Sample 2;0;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;257;128,768;Inherit;True;Property;_TextureSample1;Texture Sample 1;0;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;256;128,960;Inherit;True;Property;_TextureMask;Texture Mask;0;0;Create;True;0;0;0;False;0;False;-1;None;690da33bc257d3840b61778e20dd2d81;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;262;512,512;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleAddOpNode;285;512,768;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;284;512,256;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;287;512,880;Inherit;False;InstancedProperty;_OpacityMult;Opacity Mult;11;0;Create;True;0;0;0;False;0;False;0;1;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;283;704,256;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;286;640,768;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;864,256;Float;False;True;-1;3;ASEMaterialInspector;0;0;Lambert;SeroRonin/VFX/jhinVFX_ShanHaiScrollingShader;False;False;False;False;False;False;False;False;False;False;False;False;False;False;True;False;False;False;False;False;False;Off;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Custom;0.5;True;True;0;True;Overlay;;Transparent;All;18;all;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;2;5;False;-1;10;False;-1;0;0;False;-1;0;False;-1;5;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;2;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;269;0;259;0
WireConnection;269;1;270;0
WireConnection;275;0;273;0
WireConnection;275;1;274;0
WireConnection;277;0;275;0
WireConnection;277;1;276;0
WireConnection;267;0;269;0
WireConnection;267;1;268;0
WireConnection;264;0;267;0
WireConnection;264;2;266;0
WireConnection;281;0;277;0
WireConnection;281;2;278;0
WireConnection;282;0;281;0
WireConnection;282;2;280;0
WireConnection;282;1;279;0
WireConnection;258;0;264;0
WireConnection;258;2;260;0
WireConnection;258;1;261;0
WireConnection;272;0;255;0
WireConnection;272;1;282;0
WireConnection;257;0;255;0
WireConnection;257;1;258;0
WireConnection;262;0;256;1
WireConnection;262;1;257;0
WireConnection;285;0;256;1
WireConnection;285;1;256;2
WireConnection;284;0;256;2
WireConnection;284;1;272;0
WireConnection;283;0;284;0
WireConnection;283;1;262;0
WireConnection;286;0;285;0
WireConnection;286;1;287;0
WireConnection;0;0;283;0
WireConnection;0;9;286;0
ASEEND*/
//CHKSM=072A5FFA07A606606C4491251C5159F2C0200FCD