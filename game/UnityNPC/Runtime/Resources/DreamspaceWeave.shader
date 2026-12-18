Shader "Dreamspace/Handpainted"
{
    Properties
    {
        _MainTex ("Palette", 2D) = "white" {}
        _BaseMap ("Palette", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Character"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back ZWrite On
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            struct appdata {
                float4 pos:POSITION;
                float3 normal:NORMAL;
                float2 uv:TEXCOORD0;
                float4 rest:TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct varyings {
                float4 pos:SV_POSITION;
                float3 normal:TEXCOORD0;
                float3 ws:TEXCOORD1;
                float4 rest:TEXCOORD2;
                float2 uv:TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            varyings vert(appdata a)
            {
                varyings o;
                UNITY_SETUP_INSTANCE_ID(a);
                UNITY_INITIALIZE_OUTPUT(varyings,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(a.pos);
                o.ws=mul(unity_ObjectToWorld,a.pos).xyz;
                o.normal=UnityObjectToWorldNormal(a.normal);
                o.rest=a.rest;
                o.uv=a.uv;
                return o;
            }
            float hash21(float2 p)
            {
                float3 p3=frac(p.xyx*float3(.1031,.1030,.0973));
                p3+=dot(p3,p3.yzx+33.33);
                return frac((p3.x+p3.y)*p3.z);
            }
            half4 frag(varyings i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 v=normalize(_WorldSpaceCameraPos-i.ws);
                float3 n=normalize(i.normal);
                float3 side=normalize(UNITY_MATRIX_V[0].xyz);
                float3 key=normalize(v*.72+side*.62+float3(0,.84,0));
                float3 halfVec=normalize(v+key);
                float3 p=i.rest.xyz;
                int m=(int)floor(i.rest.w+.5);
                float nv=saturate(dot(n,v));
                float fresnel=pow(1-nv,3.2);
                float nl=dot(n,key);
                float nh=saturate(dot(n,halfVec));
                float3 base=tex2D(_MainTex,i.uv).rgb;
                if(m==7)
                {
                    // Iris, limbal ring and corneal highlights share the lid surface.
                    // p.xy is measured in local iris radii and folds with the blink.
                    float2 eye=p.xy;
                    float rad=length(eye);
                    float2 pupil=eye*float2(p.z,1);
                    float feather=max(.026,fwidth(rad)*.64);
                    float spoke=sin(atan2(eye.x,eye.y)*36+sin(rad*6))*.11;
                    float glow=1.03-.66*eye.y+spoke;
                    float flesh=smoothstep(-1,1,eye.y);
                    float3 sclera=lerp(float3(.97,.87,.79),float3(.48,.4,.37),flesh);
                    float3 iris=base*glow+float3(.014,.026,.032);
                    iris*=1-.78*smoothstep(.68,.94,rad);
                    iris=lerp(float3(.01,.006,.018),iris,smoothstep(.44-feather,.45+feather,length(pupil)));
                    iris+=base*.35*exp(-abs(rad-.55)*16);
                    float3 result=lerp(iris,sclera,smoothstep(.95-feather,.95+feather,rad));
                    result+=.87*(1-smoothstep(.115,.21,length(eye-float2(.35,.4))));
                    result+=.34*(1-smoothstep(.045,.13,length(eye+float2(.45,.43))));
                    return half4(result,1);
                }
                float2 coord=float2(p.x+p.z*.68,p.y+p.z*.20);
                float3 sky=float3(.58,.77,1.0);
                float3 sun=float3(1.0,.845,.63);
                float wrap=smoothstep(-.5,.84,nl);
                float3 light=lerp(float3(.34,.36,.50),float3(1.2,1.07,.98),wrap);
                float shade=saturate(n.y*.6+.47);
                light*=lerp(.78,1.08,shade);
                float rim=smoothstep(.04,.8,dot(n,normalize(-side+float3(0,.72,0)-.24*v)));
                float occlusion=lerp(.72,1.0,smoothstep(.02,1.25,p.y));
                float px=max(length(ddx(coord)),length(ddy(coord)));
                float grain=hash21(floor(640*coord))-.5;
                float3 c=base*light*occlusion;
                if(m==0)
                {
                    // Stable warp, weft and lozenge brocade in the unskinned panel coordinates.
                    float2 q=float2(coord.x+coord.y*.68,coord.x-coord.y*.68)*116;
                    float motif=abs(sin(q.x)*sin(q.y));
                    float brocade=smoothstep(.81,.94,motif)*(1-smoothstep(.002,.009,px));
                    float warp=(sin(20*q.x)+sin(20*q.y))*(1-smoothstep(.0003,.0018,px));
                    c*=1+.046*warp+.13*grain+.20*brocade;
                    c+=.035*brocade*base.bgr+.11*fresnel*sky;
                }
                else if(m==1)
                {
                    c*=.92+.16*grain;
                    c+=sun*(.14*pow(nh,30))+.02*fresnel;
                }
                else if(m==2)
                {
                    // A cool reflected horizon, strip highlights and warm polished edges.
                    float3 r=reflect(-v,n);
                    float horizon=.42+.85*smoothstep(-.13,.24,r.y)+.52*exp(-abs(r.y+.36)*12);
                    float strip=pow(saturate(1-abs(r.y-.20+r.x*.31)),12);
                    c=base*(light*.39+horizon*.64)+sun*pow(nh,55)*.72;
                    c+=float3(.68,.82,1)*(.27*strip+.32*fresnel+.16*rim);
                    c*=1+.052*grain;
                }
                else if(m==3)
                {
                    float warmth=smoothstep(.0,.9,1-abs(nl));
                    c=base*lerp(float3(.55,.40,.41),float3(1.13,1.04,.97),smoothstep(-.68,.86,nl));
                    c*=lerp(.81,1.06,shade);
                    c+=warmth*base*float3(.1,.006,.003)+sun*.045*pow(nh,24);
                }
                else if(m==4)
                {
                    float strands=sin(coord.x*700+sin(coord.y*27)*3+sin(coord.x*340))*(1-smoothstep(.001,.004,px));
                    float band=pow(saturate(1-abs(n.y-.42)),7);
                    c*=1+.10*strands;
                    c+=band*(.036+.22*base)*(.88+.12*strands)+.055*fresnel*sky;
                }
                else if(m==5)c=base*(.91+.6*wrap+.66*fresnel)+.45*pow(nh,54);
                else if(m==6)return half4(base,1);
                c+=rim*(.035+.21*fresnel)*sky;
                c*=1-.17*smoothstep(.78,1,1-nv);
                return half4(max(c,0),1);
            }
            ENDCG
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
    FallBack "Standard"
}
