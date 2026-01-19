// Upgrade NOTE: upgraded instancing buffer 'SeroRoninVFXjhinVFX_SoulFighterFlameShader' to new syntax.

// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "SeroRonin/VFX/jhinVFX_SoulFighterFlameShader"
{
	Properties
	{
		_Texture0("Texture 0", 2D) = "white" {}
		_UVR("UV R", Vector) = (1,2,0,0)
		_UVG("UV G", Vector) = (1,1,0,0)
		_UVB("UV B", Vector) = (4,1.5,0,0)
		_ScrollR("Scroll R", Vector) = (1,1,0,0)
		_ScrollG("Scroll G", Vector) = (0,1,0,0)
		_ScrollB("Scroll B", Vector) = (1,0.8,0,0)
		_Texture1("Texture 1", 2D) = "white" {}
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" }
		Cull Off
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

		uniform sampler2D _Texture0;
		uniform float4 _Texture0_ST;
		uniform sampler2D _Texture1;
		uniform float4 _Texture1_ST;

		UNITY_INSTANCING_BUFFER_START(SeroRoninVFXjhinVFX_SoulFighterFlameShader)
			UNITY_DEFINE_INSTANCED_PROP(float2, _ScrollR)
#define _ScrollR_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _UVR)
#define _UVR_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _ScrollG)
#define _ScrollG_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _UVG)
#define _UVG_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _ScrollB)
#define _ScrollB_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
			UNITY_DEFINE_INSTANCED_PROP(float2, _UVB)
#define _UVB_arr SeroRoninVFXjhinVFX_SoulFighterFlameShader
		UNITY_INSTANCING_BUFFER_END(SeroRoninVFXjhinVFX_SoulFighterFlameShader)

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 _ScrollR_Instance = UNITY_ACCESS_INSTANCED_PROP(_ScrollR_arr, _ScrollR);
			float2 uv_Texture0 = i.uv_texcoord * _Texture0_ST.xy + _Texture0_ST.zw;
			float2 _UVR_Instance = UNITY_ACCESS_INSTANCED_PROP(_UVR_arr, _UVR);
			float2 panner231 = ( _Time.y * _ScrollR_Instance + ( uv_Texture0 * _UVR_Instance ));
			float4 tex2DNode235 = tex2D( _Texture0, panner231 );
			float2 _ScrollG_Instance = UNITY_ACCESS_INSTANCED_PROP(_ScrollG_arr, _ScrollG);
			float2 _UVG_Instance = UNITY_ACCESS_INSTANCED_PROP(_UVG_arr, _UVG);
			float2 panner240 = ( _Time.y * _ScrollG_Instance + ( uv_Texture0 * _UVG_Instance ));
			float4 tex2DNode234 = tex2D( _Texture0, panner240 );
			float2 _ScrollB_Instance = UNITY_ACCESS_INSTANCED_PROP(_ScrollB_arr, _ScrollB);
			float2 _UVB_Instance = UNITY_ACCESS_INSTANCED_PROP(_UVB_arr, _UVB);
			float2 panner239 = ( _Time.y * _ScrollB_Instance + ( uv_Texture0 * _UVB_Instance ));
			float4 tex2DNode241 = tex2D( _Texture0, panner239 );
			float4 appendResult254 = (float4(tex2DNode235.r , tex2DNode234.g , tex2DNode241.b , 0.0));
			float2 uv_Texture1 = i.uv_texcoord * _Texture1_ST.xy + _Texture1_ST.zw;
			float4 temp_output_216_0 = ( appendResult254 * tex2D( _Texture1, uv_Texture1 ) );
			o.Alpha = temp_output_216_0.x;
		}

		ENDCG
		CGPROGRAM
		#pragma surface surf Lambert alpha:fade keepalpha fullforwardshadows 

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
870;73;1088;911;-555.8519;-60.63669;1.376465;True;False
Node;AmplifyShaderEditor.TexturePropertyNode;8;-1176.67,598.4613;Inherit;True;Property;_Texture0;Texture 0;0;0;Create;True;0;0;0;False;0;False;1608000747f47ed4580e36aa55ff5e04;1608000747f47ed4580e36aa55ff5e04;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.Vector2Node;247;-608,1024;Inherit;False;InstancedProperty;_UVG;UV G;2;0;Create;True;0;0;0;True;0;False;1,1;1,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;248;-665.4204,1248;Inherit;False;InstancedProperty;_UVB;UV B;3;0;Create;True;0;0;0;True;0;False;4,1.5;1.5,0.5;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;246;-608,768;Inherit;False;InstancedProperty;_UVR;UV R;1;0;Create;True;0;0;0;True;0;False;1,2;1,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.TextureCoordinatesNode;232;-832,768;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.Vector2Node;243;-448,1120;Inherit;False;InstancedProperty;_ScrollG;Scroll G;5;0;Create;True;0;0;0;True;0;False;0,1;0,1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.Vector2Node;242;-448,864;Inherit;False;InstancedProperty;_ScrollR;Scroll R;4;0;Create;True;0;0;0;True;0;False;1,1;1,-1;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;250;-448,1024;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SimpleTimeNode;233;-863.1818,1065.809;Inherit;False;1;0;FLOAT;1;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;251;-448,1248;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.Vector2Node;244;-448,1344;Inherit;False;InstancedProperty;_ScrollB;Scroll B;6;0;Create;True;0;0;0;True;0;False;1,0.8;0.3,1.15;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;249;-448,768;Inherit;False;2;2;0;FLOAT2;0,0;False;1;FLOAT2;0,0;False;1;FLOAT2;0
Node;AmplifyShaderEditor.TexturePropertyNode;260;22.73788,1320.787;Inherit;True;Property;_Texture1;Texture 1;7;0;Create;True;0;0;0;False;0;False;4f668dc813670734c965af73768d7ed3;4f668dc813670734c965af73768d7ed3;False;white;Auto;Texture2D;-1;0;2;SAMPLER2D;0;SAMPLERSTATE;1
Node;AmplifyShaderEditor.PannerNode;231;-256,768;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;1,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.PannerNode;239;-256,1248;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;1,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.PannerNode;240;-256,1024;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;1,1;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;262;304.0711,1392.404;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;241;39.46215,1112.499;Inherit;True;Property;_TextureSample3;Texture Sample 3;0;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;235;53.52666,645.5145;Inherit;True;Property;_TextureSample2;Texture Sample 2;0;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;234;41.09621,878.2802;Inherit;True;Property;_TextureSample1;Texture Sample 1;0;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.SamplerNode;261;523.2745,1298.482;Inherit;True;Property;_TextureSample4;Texture Sample 4;18;0;Create;True;0;0;0;False;0;False;-1;None;None;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.DynamicAppendNode;254;507.0305,886.0181;Inherit;True;FLOAT4;4;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;3;FLOAT;0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;216;910.4976,980.2715;Inherit;True;2;2;0;FLOAT4;1,0,0,0;False;1;COLOR;0,0,0,0;False;1;FLOAT4;0
Node;AmplifyShaderEditor.TFHCGrayscale;266;927.911,670.6069;Inherit;False;2;1;0;FLOAT3;0,0,0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;265;661.2048,539.7915;Inherit;False;3;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;264;1323.819,534.2017;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;-1;False;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;0;1643.562,697.3423;Float;False;True;-1;3;ASEMaterialInspector;0;0;Lambert;SeroRonin/VFX/jhinVFX_SoulFighterFlameShader;False;False;False;False;False;False;False;False;False;False;False;False;False;False;True;False;False;False;False;False;False;Off;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Transparent;0;True;True;0;True;Transparent;;Transparent;All;18;all;True;True;True;False;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;True;2;5;False;-1;10;False;-1;0;5;False;-1;10;False;-1;0;False;-1;1;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;8;-1;-1;-1;0;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;232;2;8;0
WireConnection;250;0;232;0
WireConnection;250;1;247;0
WireConnection;251;0;232;0
WireConnection;251;1;248;0
WireConnection;249;0;232;0
WireConnection;249;1;246;0
WireConnection;231;0;249;0
WireConnection;231;2;242;0
WireConnection;231;1;233;0
WireConnection;239;0;251;0
WireConnection;239;2;244;0
WireConnection;239;1;233;0
WireConnection;240;0;250;0
WireConnection;240;2;243;0
WireConnection;240;1;233;0
WireConnection;262;2;260;0
WireConnection;241;0;8;0
WireConnection;241;1;239;0
WireConnection;235;0;8;0
WireConnection;235;1;231;0
WireConnection;234;0;8;0
WireConnection;234;1;240;0
WireConnection;261;0;260;0
WireConnection;261;1;262;0
WireConnection;254;0;235;1
WireConnection;254;1;234;2
WireConnection;254;2;241;3
WireConnection;216;0;254;0
WireConnection;216;1;261;0
WireConnection;266;0;216;0
WireConnection;265;0;235;1
WireConnection;265;1;234;2
WireConnection;265;2;241;3
WireConnection;264;0;265;0
WireConnection;264;1;266;0
WireConnection;0;9;216;0
ASEEND*/
//CHKSM=91D93A2898352999846EDF8840DD032478F6A41A