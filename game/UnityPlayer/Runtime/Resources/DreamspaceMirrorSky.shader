Shader "Dreamspace/Mirror Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"

            float4 _Orbit, _Feet, _Partner;
            float _Ground;
            float4 vert(float4 v : POSITION):SV_POSITION
            {
                return UnityObjectToClipPos(v);
            }
            float noise(float2 p)
            {
                float3 v=frac(p.xyx*float3(.1031,.1030,.0973));
                v+=dot(v,v.yzx+33.33);
                return frac((v.x+v.y)*v.z);
            }
            float dust(float2 uv,float scale,float t)
            {
                float2 p=uv*scale+float2(.2*sin(t*.43),-t);
                float2 cell=floor(p);
                float2 offset=float2(noise(cell),noise(cell-3.48))*.76+.12;
                float2 d=frac(p)-offset;
                float r=noise(cell+4.06);
                return step(.79,r)*exp(-dot(d,d)*1400)*(.14+.3*sin(17*r+t)*sin(17*r+t));
            }
            float shadow(float2 uv,float4 feet)
            {
                float2 p=(uv-feet.xy)/max(.01,feet.z);
                p.y*=4;
                return exp(-dot(p,p)*1.8)*feet.w;
            }
            half4 frag(float4 pos:SV_POSITION):SV_Target
            {
                float2 uv=pos.xy/_ScreenParams.xy;
                if (_ProjectionParams.x>0) uv.y=1-uv.y;
                float aspect=_ScreenParams.x/_ScreenParams.y;
                uv.x*=aspect;
                float2 v=uv-_Orbit.xy;
                float radius=length(v);
                float2 polar=v/max(.0001,radius);
                float angle=atan2(v.y,v.x);
                float3 bg=float3(.003,.012,.028);
                float3 turquoise=float3(.024,.142,.162);
                float3 glow=float3(.99,.602,.245);
                float halo=exp(-4*dot(v,v));
                bg+=turquoise*halo*(.85+.18*cos(17*v.y+sin(v.x*3.1)));
                bg+=float3(.06,.065,.11)*exp(-6*length(v-float2(-.28,.3)));
                bg+=float3(.05,.083,.085)*pow(max(0.,polar.y),2)*halo;
                float t=_Time.y*.15;
                float r=radius-_Orbit.z;
                float w=1.0/_ScreenParams.y;
                float dash=abs(frac(angle*28.64789)-.5);
                float steps=1-smoothstep(.044,.09,dash);
                float ring=1-smoothstep(w,2*w,abs(r));
                ring+=.55*(1-smoothstep(0.,w,abs(r-.025)));
                ring+=.72*steps*(1-smoothstep(.004,.01,abs(r-.012)));
                float north=abs(sin(6*angle));
                ring+=.9*(1-smoothstep(w,2*w,abs(abs(r-.012)+north*.031-.012)));
                bg+=glow*_Orbit.w*(ring*.29+.04*exp(-65*abs(r)));
                bg+=glow*(dust(uv,13,t)+dust(uv,26,t*1.56)*.6);
                float horizon=smoothstep(_Ground+.015,_Ground+.11,uv.y);
                float3 floorColor=float3(.01,.024,.041)+.034*exp(-3*length(v));
                bg=lerp(floorColor,bg,.38+.62*horizon);
                bg*=1-.84*max(shadow(uv,_Feet),shadow(uv,_Partner));
                bg*=.98+.04*noise(pos.xy);
                return half4(bg,1);
            }
            ENDCG
        }
    }
}
