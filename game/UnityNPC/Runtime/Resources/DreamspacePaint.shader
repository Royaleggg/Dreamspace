Shader "Dreamspace/Painted figure"
{
    Properties { _MainTex ("Painted atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back ZWrite On
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct appdata
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float2 finish : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float3 world : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half2 finish : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            varyings vert(appdata v)
            {
                varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.position=UnityObjectToClipPos(v.position);
                o.world=mul(unity_ObjectToWorld,v.position).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.uv=v.uv;
                o.finish=v.finish;
                return o;
            }
            half4 frag(varyings i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n=normalize(i.normal);
                float3 eye=normalize(_WorldSpaceCameraPos-i.world);
                float3 side=normalize(UNITY_MATRIX_V[0].xyz);
                float3 light=normalize(eye*.77-side*.54+float3(0,.86,0));
                float3 ink=tex2D(_MainTex,i.uv).rgb;
                // The projection includes studio lighting. Keep the fill broad and
                // reserve the moving highlights for polished fittings and crystals.
                float key=saturate(dot(n,light)*.76+.24);
                float rim=pow(1-saturate(dot(eye,n)),3.5)*saturate(n.y+.47);
                float brass=smoothstep(.1,.48,ink.g)*smoothstep(.01,.16,ink.r-ink.b);
                float crystal=smoothstep(.025,.28,ink.g-ink.r);
                float gloss=pow(saturate(dot(n,normalize(light+eye))),36);
                float3 lit=ink*lerp(float3(.63,.70,.82),float3(1.22,1.16,1.11),key);
                lit+=gloss*(.009+.23*brass+.12*crystal);
                lit+=rim*float3(.10,.19,.23)+crystal*float3(.0,.08,.12);
                // Separately modeled hands and fittings use plain swatches.
                // Give the knuckles a stronger form shadow and the brass a tighter glint.
                float metal=i.finish.y;
                float ndl=dot(n,light);
                float wrap=saturate(ndl*.69+.33);
                float3 hand=ink*lerp(float3(.26,.21,.24),float3(1.25,1.15,1.09),wrap);
                float glint=pow(saturate(dot(n,normalize(light+eye))),lerp(15,52,metal));
                hand+=lerp(.034,.56,metal)*glint;
                hand+=rim*float3(.15,.23,.26)+crystal*float3(.01,.14,.19);
                lit=lerp(lit,hand,i.finish.x);
                return half4(lit,1);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
