using UnityEngine;

namespace Dreamspace.Player
{
    public sealed partial class TravelerRig
    {
        // Horizontal sections of the skull. Front features use the same surface
        // as the skull so the eyelids and paint follow the cheek and jaw sliders.
        Traveler likeness;
        float breadth;
        static readonly float[] Levels={1.489f,1.496f,1.514f,1.540f,1.566f,1.594f,1.62f,1.657f,1.696f,1.728f,1.747f,1.752f};
        static readonly float[] Depths={.009f,.042f,.073f,.090f,.101f,.108f,.112f,.116f,.107f,.081f,.047f,.002f};
        static readonly float[] Offsets={.064f,.044f,.023f,.011f,.001f,-.006f,-.009f,-.015f,-.022f,-.023f,-.024f,-.024f};
        readonly float[] widths=new float[12];

        static float ProfileAt(float[] samples,float y)
        {
            int i=0;
            while(i<Levels.Length-2 && y>Levels[i+1])i++;
            float u=Mathf.InverseLerp(Levels[i],Levels[i+1],y);
            float a=samples[Mathf.Max(0,i-1)], b=samples[i], c=samples[i+1], d=samples[Mathf.Min(i+2,samples.Length-1)];
            return b+.5f*u*(c-a+u*(2*a-5*b+4*c-d+u*(3*(b-c)+d-a)));
        }

        static float Bell(float x,float y,float dx,float dy)
        {
            x/=dx;y/=dy;return Mathf.Exp(-(x*x+y*y));
        }

        float Relief(float x,float y)
        {
            var a=likeness;
            x=Mathf.Abs(x);
            float nose=.011f+a.nose*.008f;
            float s=(.012f+a.nose*.012f)*Bell(x,y-1.558f,nose,.013f)
                +.012f*Bell(x,y-1.583f,.011f,.038f)
                +.006f*Bell(x-.012f,y-1.555f,.008f,.007f)
                -.005f*Bell(x-.04f,y-1.594f,.024f,.012f)
                +.0045f*Bell(x-.04f,y-1.613f,.031f,.011f)
                +.007f*Bell(x-.049f,y-1.57f,.026f,.021f)
                +.004f*Bell(x,y-1.532f,.029f,.01f)
                +(.001f+a.chin*.005f)*Bell(x,y-1.504f,.025f,.013f);
            if(a.race==3 || a.race==4)s+=.021f*Bell(x,y-1.54f,.052f,.033f);
            if(a.race==6)s+=.008f*Bell(x,y-1.52f,.052f,.028f);
            return s;
        }

        Vector3 OnFace(float x,float y,float lift)
        {
            float u=x/Mathf.Max(.004f,ProfileAt(widths,y));
            float z=Mathf.Sqrt(Mathf.Max(0,1-u*u));
            return V(x,y,ProfileAt(Offsets,y)+(ProfileAt(Depths,y)+Relief(x,y))*z+lift);
        }

        void Strip(int c,float x0,float y0,float x1,float y1,float arch,float h,float lift,bool round=false)
        {
            if(x1<x0){(x0,x1)=(x1,x0);(y0,y1)=(y1,y0);}
            for(int k=0;k<=24;k++)
            {
                float t=k/24f,w=4*t*(1-t);
                float y=Mathf.Lerp(y0,y1,t)+w*arch;
                float x=Mathf.Lerp(x0,x1,t),r=(round?Mathf.Sqrt(w):w)*h+.00008f;
                int i=AddPoint(OnFace(x,y-r,lift),c);
                AddPoint(OnFace(x,y+r,lift),c);
                if(k==0)continue;
                Tri(i-2,i,i+1);Tri(i-2,i+1,i-1);
            }
        }

        void Dot(int c,float x,float y,float rx,float ry,float depth)
            =>Strip(c,x-rx,y,x+rx,y,0,ry,depth,true);

        void Cornea(int iris,float center,float y,float width,float height,float slant,bool reptile)
        {
            const int rows=9;
            surface=7;
            for(int i=0;i<=32;i++)
            {
                float u=i/16f-1;
                float x=center+width*u;
                float span=(1-u*u);
                for(int j=0;j<rows;j++)
                {
                    float v=(j*.25f-1)*height*span+.5f*slant*u;
                    float bulge=span*(1-Mathf.Pow(j*.25f-1,2));
                    int k=AddPoint(OnFace(x,y+v,.0032f+.002f*bulge),iris);
                    binding[k]=new Vector4((x-center+.0018f*Mathf.Sign(center))/height,v/height,reptile?2.15f:1,7);
                    if(i==0||j==0)continue;
                    Tri(k-rows-1,k-1,k);Tri(k-rows-1,k,k-rows);
                }
            }
            surface=6;
        }

        void Portrait(Traveler a,int skin,int hair,int iris,int metal)
        {
            likeness=a;
            breadth=a.frame==1?.094f:a.frame==2?.101f:.098f;
            if(a.race==2||a.race==6)breadth+=.009f;
            float chin=.031f+.021f*a.chin, jaw=a.shape switch {1=>.071f,2=>.082f,3=>.054f,_=>.064f};
            float cheek=breadth*(a.shape==1?1.025f:a.shape==3?1.012f:.97f);
            widths[0]=.005f;widths[1]=chin*.79f;widths[2]=(jaw+chin)*.5f;
            widths[3]=jaw+.009f;widths[4]=cheek*.96f;widths[5]=breadth*.986f;
            widths[6]=breadth;widths[7]=breadth;widths[8]=breadth*.934f;
            widths[9]=breadth*.695f;widths[10]=.035f;widths[11]=.002f;
            joint=1;surface=3;
            Ring(skin,V(0,1.415f,-.014f),V(0,1.56f,-.015f),.059f,.047f,1.02f,32);
            joint=2;
            const int count=92;
            for(int j=0;j<=72;j++)
            {
                float y=Mathf.Lerp(Levels[0],Levels[11],j/72f);
                float w=ProfileAt(widths,y),z=ProfileAt(Depths,y),off=ProfileAt(Offsets,y);
                int begin=verts.Count;
                for(int i=0;i<count;i++)
                {
                    float angle=Mathf.PI*2*i/count;
                    float x=w*Mathf.Cos(angle),s=Mathf.Sin(angle);
                    AddPoint(V(x,y,off+(z+(s>0?Relief(x,y):0))*s),skin);
                }
                if(j>0)JoinRings(begin,count);
            }

            bool drake=a.race==3,scale=drake||a.race==4;
            int lip=Shade(skin,.74f);
            float mouth=.016f+.014f*a.mouth;
            surface=6;
            Strip(lip,-mouth,1.534f,mouth,1.534f,-.0009f,.0033f,.001f);
            Strip(0x542d30,-mouth,1.534f,mouth,1.534f,-.0021f,.0011f,.002f);
            Strip(Shade(skin,1.13f),-.009f,1.529f,.009f,1.529f,-.0006f,.00085f,.0018f);
            for(int i=0;i<2;i++)
            {
                int s=i==0?-1:1;
                float x=s*(.033f+.013f*a.span),eye=.016f+.009f*a.eyes,h=.0068f+.006f*a.eyes;
                float y=1.594f;
                float angle=a.frame==2?.002f:.0038f;
                int ink=0x271925;
                surface=3;
                var start=V(s*(breadth-.013f),1.573f,.002f);
                bool points=a.race==1||a.race==5||scale;
                var tip=points ? V(s*(breadth+.036f+a.ears*(a.race==5?.037f:.087f)),1.614f+a.ears*.047f,-.045f)
                               : V(s*(breadth+.013f),1.593f+.016f*a.ears,-.008f);
                Orb(skin,start.x+s*.008f,1.572f,-.004f,.017f,.03f,.014f);
                if(points)
                {
                    Ring(skin,start,tip,.028f,.001f,.55f,20);
                    Ring(Shade(skin,.72f),start+V(.007f*s,0,.01f),Vector3.Lerp(start,tip,.79f)+V(0,0,.003f),.013f,.0002f,.48f,14);
                }
                surface=2;
                Orb(metal,s*(breadth+.005f),1.551f,.012f,.006f,.006f,.004f);
                Ring(metal,V(s*(breadth+.005f),1.55f,.01f),V(s*(breadth+.005f),1.529f,.01f),.0016f,.001f);
                surface=5;
                var gem=V(s*(breadth+.005f),1.525f,.01f);
                Ring(iris,gem-Vector3.up*.011f,gem,.0003f,.006f,1,6);
                Ring(iris,gem,gem+Vector3.up*.008f,.006f,.0003f,1,6);

                joint=2;surface=6;
                Dot(Shade(skin,.53f),s*(.008f+.003f*a.nose),1.5515f,.0032f,.0013f,.00125f);
                float slope=.010f*(a.brow-.48f);
                Strip(Shade(hair,.62f),x-s*.025f,1.614f+slope,x+s*.032f,1.614f-slope,.0065f,a.frame==2?.0048f:.0035f,.0016f);
                Strip(Shade(skin,.77f),x-s*eye,1.598f,x+s*eye,1.598f+angle,h+.002f,.001f,.0016f);
                joint=3;
                Cornea(iris,x,y,eye,h,angle*s,scale);
                Strip(ink,x-s*eye,y-angle*.53f,x+s*eye,y+angle*.52f,h+.00085f,.00185f,.0042f);
                Strip(ink,x-s*eye,y-angle*.53f,x+s*eye,y+angle*.52f,-h-.00035f,.00078f,.004f);
                Strip(ink,x+s*.010f,y+h*.8f,x+s*(eye+.006f),y+.006f,.0005f,.0012f,.0043f);

                joint=2;surface=6;
                if(a.scar==i+1||a.scar==3)
                {
                    Strip(Shade(skin,.57f),s*.056f,1.584f,s*.066f,1.544f,.002f,.002f,.001f);
                    Strip(Shade(skin,1.2f),s*.057f,1.584f,s*.067f,1.544f,.002f,.0015f,.0017f);
                }
                if(a.paint!=0)
                    for(int k=0;k<3;k++)
                    {
                        int dye=Traveler.Metal[a.pigment];
                        if(a.paint==2)Dot(dye,s*(.049f+.008f*k),1.574f-.004f*k,.0026f,.003f,.0025f);
                        else Strip(dye,s*(.041f+k*.008f),1.578f-.003f*k,s*.079f,
                            1.588f-k*(a.paint==3?.013f:.007f),-.006f,.0019f,.0028f);
                    }
                if(a.race==6||drake)
                {
                    surface=3;
                    var tooth=OnFace(.024f*s,1.521f,-.004f);
                    Ring(0xf9e5ba,tooth,tooth+V(.002f*s,.031f,.021f),.0068f,.0003f,1,14);
                }
                if(scale)
                {
                    int hue=drake?Traveler.Scales[a.element]:Shade(skin,.69f);
                    surface=2;
                    for(int k=0;k<6;k++)
                    {
                        var scalePos=OnFace(s*(.076f-k*.0035f),1.602f+k*.009f,.001f);
                        Orb(k%3==2?metal:hue,scalePos.x,scalePos.y,scalePos.z,.0051f,.008f,.005f);
                    }
                    if(drake)Horn(s,hue,metal,a.ears);
                }
            }
            Locks(a,hair,metal);
        }

        // Sweep a flattened tapered lock along a quadratic spine. The moving
        // cross-section keeps the sides curved even on the back of the head.
        void Curl(int dye,Vector3 root,Vector3 elbow,Vector3 tip,float radius,float thick,float taper=.018f)
        {
            Vector3 side=Vector3.zero;
            const int count=10;
            for(int i=0;i<=10;i++)
            {
                float t=i*.1f,s=1-t;
                var center=s*s*root+2*t*s*elbow+t*t*tip;
                var axis=(s*(elbow-root)+t*(tip-elbow)).normalized;
                if(i==0)
                {
                    side=Vector3.Cross(axis,Mathf.Abs(axis.z)>.92f?Vector3.up:Vector3.forward);
                }
                side=Vector3.ProjectOnPlane(side,axis).normalized;
                var depth=Vector3.Cross(side,axis);
                float w=Mathf.Lerp(.8f,taper,t)+.46f*Mathf.Sin(t*Mathf.PI);
                int first=verts.Count;
                for(int k=0;k<count;k++)
                {
                    float ang=k*(2*Mathf.PI/count);
                    AddPoint(center+w*(side*(radius*Mathf.Cos(ang))+depth*(thick*Mathf.Sin(ang))),dye);
                }
                if(i>0)JoinRings(first,count);
            }
        }

        void Horn(int s,int hue,int metal,float length)
        {
            var a=V(.074f*s,1.646f,.035f);
            var b=V(.142f*s,1.72f,.018f);
            var c=V(s*(.099f+.04f*length),1.758f+.098f*length,-.100f);
            for(int i=0;i<16;i++)
            {
                Vector3 HornPoint(float t)=>a*((1-t)*(1-t))+b*(2*t*(1-t))+c*(t*t);
                float t=i/16f,u=(i+1)/16f;
                int color=i==4||i==8?metal:i>=13?0xffefd0:Shade(hue,.62f+t*.54f);
                float r=.034f*(1-t);
                Ring(color,HornPoint(t),HornPoint(u),r+.0014f,.034f*(1-u)+.0005f,.84f);
            }
        }

        void Locks(Traveler a,int hair,int trim)
        {
            joint=2;surface=4;
            if(a.style!=0)
            {
                // Curved scalp cap with a raised hairline, lower at the ears and nape.
                const int sides=48;
                for(int j=0;j<=16;j++)
                {
                    int f=verts.Count;
                    for(int i=0;i<sides;i++)
                    {
                        float angle=2*Mathf.PI*i/sides, front=Mathf.Sin(angle);
                        float lat=Mathf.Lerp(-.56f+.94f*front,Mathf.PI*.499f,j/16f);
                        AddPoint(V(Mathf.Cos(angle)*Mathf.Cos(lat)*(breadth+.014f),1.631f+.136f*Mathf.Sin(lat),-.02f+.13f*front*Mathf.Cos(lat)),hair);
                    }
                    if(j>0)JoinRings(f,sides);
                }
                bool longCut=a.style==2, bun=a.style==3, windswept=a.style==4;
                for(int k=0;k<25;k++)
                {
                    float angle=Mathf.Lerp(-.45f,Mathf.PI+.45f,k/24f);
                    float s=Mathf.Cos(angle),z=-Mathf.Sin(angle);
                    float fall=longCut?.26f+.088f*Mathf.Abs(z):bun?.052f:.115f;
                    Vector3 start=V(s*.063f,1.729f,z*.064f-.025f);
                    Vector3 bend=V(s*.145f,1.678f,z*.165f-.022f);
                    Vector3 tail=V(s*.09f+.019f*Mathf.Sin(k*1.7f),1.63f-fall+.027f*Mathf.Sin(k*2.35f),z*(longCut?.182f:.12f)-.042f);
                    if(windswept)
                    {
                        bend.y+=.045f;
                        tail=V(.15f*s,1.58f+.155f*Mathf.Abs(z)+.032f*Mathf.Sin(k),z*.136f-.082f);
                    }
                    if(bun)tail=V(.04f*s,1.685f,-.145f);
                    Curl(Shade(hair,.77f+.15f*(k%4)),start,bend,tail,.021f,.024f);
                }
                for(int k=-6;k<=6;k++)
                {
                    float side=k/6f;
                    var start=V(.033f*side+.024f,1.733f,.009f);
                    var control=V(.085f*side+.015f,1.778f+.011f*Mathf.Cos(k),.112f-.038f*side*side);
                    float tip=1.626f+.019f*Mathf.Sin(k*1.72f)-.062f*Mathf.Pow(Mathf.Abs(side),5);
                    var end=V(.102f*side-.018f*(1-side*side),tip,.119f-.064f*side*side);
                    if(windswept)
                    {
                        control+=V(-.02f,.012f,.058f);
                        end=V(.09f*side+.048f,1.75f+.053f*Mathf.Sin(4*k),-.11f);
                    }
                    if(bun){control.y+=.014f;end.y+=.035f;}
                    Curl(Shade(hair,.78f+.13f*((k+6)%5)),start,control,end,.022f,.019f);
                    if(!windswept)Curl(Shade(hair,1.34f),start,control+V(.006f,0,.027f),end,.0021f,.0045f);
                }
                foreach(int s in new[]{-1,1})
                {
                    Curl(hair,V(.065f*s,1.692f,.027f),V(.127f*s,1.642f,.052f),V(.089f*s,longCut?1.407f:1.548f,.06f),.019f,.017f);
                    if(longCut)Curl(Shade(hair,1.2f),V(.076f*s,1.658f,.036f),V(.122f*s,1.54f,.066f),V(.118f*s,1.322f,.141f),.02f,.015f);
                }
                if(bun)
                {
                    Orb(hair,0,1.74f,-.115f,.074f,.076f,.078f);
                    for(int i=0;i<10;i++)
                    {
                        float a0=i*Mathf.PI*.2f;
                        Curl(Shade(hair,.92f+.15f*(i%3)),V(0,1.68f,-.10f),V(.134f*Mathf.Sin(a0),1.75f,-.118f+.139f*Mathf.Cos(a0)),V(0,1.81f,-.107f),.024f,.023f);
                    }
                    surface=2;
                    Ring(trim,V(-.10f,1.701f,-.13f),V(.109f,1.77f,-.13f),.004f,.002f);
                    Orb(trim,.105f,1.77f,-.13f,.012f,.012f,.012f);
                }
            }
            if(a.beard>0)
            {
                surface=4;
                float length=a.beard==1?.032f:.115f;
                for(int k=-11;k<=11;k++)
                {
                    float s=k/11f;
                    var p=OnFace(s*.067f,1.519f+.032f*s*s,-.004f);
                    Curl(Shade(hair,.86f+.09f*(k%4)),p,p+V(s*.006f,-.026f,.016f),
                        V(s*.065f,1.498f-length+(.03f+.48f*length)*s*s,.099f-.068f*s*s),.012f,.011f);
                }
                foreach(int s in new[]{-1,1})
                    Curl(hair,V(.004f*s,1.545f,.107f),V(.025f*s,1.544f,.123f),V(.044f*s,1.520f,.097f),.0075f,.006f);
            }
        }
    }
}
