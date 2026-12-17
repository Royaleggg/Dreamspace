using UnityEngine;

namespace Dreamspace.Player
{
    public sealed partial class TravelerRig
    {
        // Profiles run from the feet up in bind space. Shared rings allow the normals
        // to turn smoothly at the ankle, calf, waist and shoulder.
        void Tailor(int color, int material, int segments,
            params (float y, float x, float z, float width, float depth)[] profile)
        {
            surface=material;
            int first=verts.Count;
            foreach(var p in profile)
            {
                for(int n=0;n<segments;n++)
                {
                    float a=n*2*Mathf.PI/segments;
                    AddPoint(V(p.x+Mathf.Cos(a)*p.width,p.y,p.z+Mathf.Sin(a)*p.depth),color);
                }
            }
            int last=first+(profile.Length-1)*segments;
            for(int i=0;i<segments;i++)
            {
                int j=(i+1)%segments;
                for(int p=first;p<last;p+=segments)
                {
                    Tri(p+i,p+segments+i,p+j);
                    Tri(p+j,p+segments+i,p+segments+j);
                }
                if(i>0 && i<segments-1)
                {
                    Tri(first,first+i,first+j);
                    Tri(last,last+j,last+i);
                }
            }
        }

        // A raised, bevelled line following the garment. The three rails share a crown.
        void Piping(int color, float width, params Vector3[] path)
        {
            int start=verts.Count;
            for(int i=0;i<path.Length;i++)
            {
                Vector3 d=path[Mathf.Min(i+1,path.Length-1)]-path[Mathf.Max(i-1,0)];
                Vector3 side=V(d.y,-d.x,0).normalized*width;
                if(i==0 || i==path.Length-1)side*=.23f;
                AddPoint(path[i]-side,color);
                AddPoint(path[i]+Vector3.forward*width*.49f,color);
                AddPoint(path[i]+side,color);
                if(i==0) continue;
                for(int j=0;j<2;j++)
                {
                    int k=start+3*(i-1)+j;
                    Tri(k,k+1,k+3);
                    Tri(k+1,k+4,k+3);
                }
            }
        }

        void Cabochon(int color, float x, float y, float z, float w, float h, float d)
        {
            var hub=V(x,y,z+d);
            var offset=V(x,y,z);
            for(int i=0;i<8;i++)
            {
                Vector3 Edge(int n)
                {
                    float a=n*Mathf.PI*.25f, scale=n%2==1?.84f:1;
                    return offset+V(w*Mathf.Cos(a)*scale,h*Mathf.Sin(a)*scale,0);
                }
                // Split each facet along both edges to catch a separate highlight.
                int c=i%3==1?Shade(color,.78f):color;
                Tri(AddPoint(Edge(i),c),AddPoint(Edge(i+1),c),AddPoint(hub,c));
            }
        }

        // Each band has its own edge normals so a welt can meet the adjoining
        // cloth exactly without smoothing away the metallic highlight.
        void StitchAround(int color,System.Func<float,float,float,Vector3> fit,
            float from,float liftA,float to,float liftB,int material=-1)
        {
            if(material>=0)surface=material;
            const int count=56;
            int first=verts.Count;
            for(int i=0;i<count;i++)
            {
                float angle=i*2*Mathf.PI/count;
                AddPoint(fit(angle,from,liftA),color);
                AddPoint(fit(angle,to,liftB),color);
            }
            for(int i=0;i<count;i++)
            {
                int a=first+i*2,b=first+(i+1)%count*2;
                Tri(a,b,a+1);Tri(a+1,b,b+1);
            }
        }

        void Mantle(int lining,int hem,int gold,int ink,int jewel,bool mail,int steel)
        {
            // The front hangs in a shallow point. Near the throat the fall
            // diminishes and the same surface turns up to form the collar.
            Vector3 Fit(float angle,float level,float lift)
            {
                float x=Mathf.Sin(angle), z=Mathf.Cos(angle);
                float neck=Mathf.Clamp01((level-.57f)/.43f);
                float w=.217f+.009f*Mathf.Sin(level*Mathf.PI)-.148f*neck*neck;
                float d=.145f-.026f*level-.054f*neck*neck;
                float fall=.078f*Mathf.Abs(x)*(1-level)+.052f*Mathf.Max(0,-z)*(1-level);
                float y=1.242f+.197f*level+fall+.014f*level*(1-z);
                return V(x*(w+lift),y,z*(d+lift));
            }
            int dark=Shade(gold,.59f);
            int field=mail?Shade(steel,.73f):lining;
            int velvet=mail?steel:hem;
            StitchAround(hem,Fit,-.012f,-.016f,0,0,0);
            StitchAround(dark,Fit,0,0,.015f,.003f,2);
            StitchAround(gold,Fit,.015f,.003f,.041f,.003f,2);
            StitchAround(velvet,Fit,.041f,.003f,.078f,.001f,mail?2:0);
            StitchAround(gold,Fit,.078f,.001f,.09f,.002f,2);
            StitchAround(field,Fit,.09f,.002f,.31f,0,mail?2:0);
            StitchAround(field,Fit,.31f,0,.57f,0,mail?2:0);
            StitchAround(field,Fit,.57f,0,.69f,0,mail?2:0);
            StitchAround(field,Fit,.69f,0,.77f,0,mail?2:0);
            StitchAround(dark,Fit,.77f,0,.784f,.002f,2);
            StitchAround(gold,Fit,.784f,.002f,.804f,.003f,2);
            StitchAround(hem,Fit,.804f,.003f,.87f,.002f,0);
            StitchAround(hem,Fit,.87f,.002f,.921f,.002f,0);
            StitchAround(hem,Fit,.921f,.002f,.955f,.002f,0);
            StitchAround(gold,Fit,.955f,.002f,.978f,.0025f,2);
            StitchAround(dark,Fit,.978f,.0025f,1,0,2);
            StitchAround(hem,Fit,1,0,1.02f,-.026f,0);

            // Curls are cubic curves in garment coordinates. Their bases follow
            // the same curved panel as the clasp even at the outside shoulders.
            surface=2;
            for(int side=-1;side<=1;side+=2)
            {
                void Scroll(int color,float width,float x0,float y0,float x1,float y1,
                    float x2,float y2,float x3,float y3)
                {
                    var path=new Vector3[15];
                    for(int i=0;i<path.Length;i++)
                    {
                        float t=i/(float)(path.Length-1),u=1-t;
                        float x=u*u*u*x0+3*u*u*t*x1+3*u*t*t*x2+t*t*t*x3;
                        float y=u*u*u*y0+3*u*u*t*y1+3*u*t*t*y2+t*t*t*y3;
                        path[i]=Fit(side*x,y,.004f);
                    }
                    Piping(color,width,path);
                }
                // Twin tendrils share a stem at the crystal and open into leaves.
                Scroll(gold,.005f,.094f,.25f,.36f,.145f,.53f,.255f,.917f,.58f);
                Scroll(gold,.0034f,.15f,.195f,.46f,.098f,.658f,.228f,.9f,.49f);
                Scroll(gold,.003f,.28f,.228f,.25f,.5f,.522f,.537f,.49f,.376f);
                Scroll(gold,.003f,.49f,.376f,.477f,.303f,.396f,.354f,.438f,.395f);
                Scroll(gold,.003f,.597f,.337f,.639f,.505f,.546f,.549f,.39f,.567f);
                Scroll(gold,.004f,.055f,.45f,.255f,.414f,.33f,.702f,.728f,.679f);
                Scroll(gold,.0027f,.113f,.46f,.24f,.537f,.158f,.637f,.028f,.704f);
                Scroll(dark,.003f,.062f,.717f,.196f,.539f,.298f,.54f,.45f,.576f);
                Scroll(gold,.005f,.596f,.542f,.747f,.547f,.76f,.676f,.956f,.686f);
                Scroll(gold,.003f,.596f,.542f,.774f,.495f,.845f,.676f,.956f,.686f);
                var stud=Fit(side*.206f,.588f,.006f);
                Cabochon(gold,stud.x,stud.y,stud.z,.008f,.012f,.003f);
                stud=Fit(side*.685f,.209f,.008f);
                Cabochon(gold,stud.x,stud.y,stud.z,.008f,.011f,.003f);
            }
            Orb(ink,0,1.308f,.139f,.038f,.055f,.019f);
            Cabochon(gold,0,1.308f,.149f,.045f,.066f,.021f);
            surface=5;
            Cabochon(jewel,0,1.309f,.161f,.03f,.045f,.021f);
        }

        void Attire(Traveler a,int skin,int coat,int gold,int hem,int ink,int leather,int linen)
        {
            int school=a.school;
            int jewel=Traveler.Irises[(school+2)%10];
            bool mail=a.outfit==2 || (a.outfit==0 && (school==3 || school==6 || school==8));
            bool parade=a.outfit==3;
            bool silk=a.outfit==1 || (a.outfit==0 && (school==2 || school==9));
            int steel=school==6 || school==2 ? 0x9daec3 : 0x475367;
            int lining=silk?linen:hem;
            int chest=mail?steel:coat;
            int rim=Shade(gold,.68f);
            float waist=a.frame==1?.116f:a.frame==2?.147f:.134f;
            float broad=a.frame==2?.19f:.176f;
            float depth=a.frame==1?.128f:.116f;

            joint=0;
            Tailor(ink,0,16,(.787f,0,0,.119f,.081f),(.861f,0,-.012f,.166f,.117f),
                (.947f,0,-.007f,.164f,.112f),(1.024f,0,0,waist,.093f));
            joint=1;
            Tailor(chest,mail?2:0,24,(.95f,0,0,.157f,.111f),(1.028f,0,0,waist,.094f),
                (1.107f,0,0,waist+.004f,.092f),(1.186f,0,0,waist+.022f,.104f),
                (1.266f,0,.008f,broad-.006f,depth),(1.338f,0,.006f,broad,.111f),
                (1.377f,0,0,broad+.015f,.094f),(1.415f,0,0,.111f,.081f),(1.431f,0,0,.064f,.068f));

            // Fit the lamellae to the same torso as the undercoat. At the flank
            // their rolled lower edges turn continuously into the back plate.
            for(int row=0;row<(mail?4:2);row++)
            {
                float anchor=1.19f-row*.042f;
                Vector3 Rib(float angle,float h,float lift)
                {
                    float c=Mathf.Cos(angle), x=Mathf.Sin(angle);
                    float y=anchor+.061f*Mathf.Abs(x)+h;
                    float w=Mathf.Lerp(waist+.004f,waist+.022f,(y-1.107f)/.079f);
                    float d=Mathf.Lerp(.092f,.104f,(y-1.107f)/.079f);
                    float t=Mathf.Clamp01((y-1.186f)/.08f);
                    w=Mathf.Lerp(w,broad-.006f,t);
                    d=Mathf.Lerp(d,depth,t);
                    return V(x*(w+lift),y,c*(d+lift)+.008f*t);
                }
                surface=mail?2:0;
                float roll=mail?.013f:.005f;
                int edge=mail?Shade(steel,.71f):Shade(coat,.8f);
                StitchAround(edge,Rib,-.004f,.0005f,.001f,roll);
                StitchAround(row%2==0?gold:rim,Rib,.001f,roll,.007f,roll+.001f,2);
                StitchAround(mail?steel:edge,Rib,.007f,roll+.001f,mail?.046f:.015f,.001f,mail?2:0);
            }
            Mantle(lining,hem,gold,ink,jewel,mail,steel);

            // Bind the sash to the same joint as the skirt to keep their seam
            // intact while the upper body turns or breathes.
            joint=0;
            Tailor(hem,0,32,(.941f,0,0,.174f,.126f),(.989f,0,0,.169f,.122f),(1.05f,0,0,waist+.017f,.107f));
            Tailor(leather,1,32,(.965f,0,0,.178f,.13f),(.99f,0,0,.177f,.131f),(1.024f,0,0,waist+.026f,.119f));
            Tailor(Shade(leather,1.32f),1,32,(.965f,0,0,.179f,.131f),(.971f,0,0,.18f,.132f));
            surface=2;
            Cabochon(gold,0,.994f,.126f,.057f,.048f,.018f);
            Cabochon(ink,0,.994f,.134f,.035f,.03f,.014f);
            Cabochon(gold,0,.994f,.147f,.015f,.022f,.006f);
            for(int s=-1;s<=1;s+=2)
            {
                float x=.09f*s;
                Ring(rim,V(x,.966f,.112f),V(x,1.019f,.103f),.009f,.009f);
                Orb(gold,x,.997f,.118f,.008f,.008f,.005f);
                Piping(gold,.0025f,V(x*.53f,.982f,.129f),V(x*.704f,.995f,.126f),V(x*.52f,1.009f,.125f));
                Piping(rim,.0025f,V(x*.66f,.978f,.126f),V(x*.829f,.995f,.121f),V(x*.65f,1.013f,.12f));
            }
            Tailor(leather,1,10,(.93f,-.139f,.101f,.036f,.035f),(.992f,-.132f,.076f,.024f,.028f));
            Tailor(leather,1,10,(.832f,-.141f,.101f,.044f,.034f),(.849f,-.14f,.103f,.062f,.047f),
                (.93f,-.139f,.101f,.061f,.043f),(.975f,-.13f,.085f,.046f,.033f));
            surface=1;
            Orb(Shade(leather,1.32f),-.14f,.929f,.122f,.061f,.039f,.03f);
            surface=2;
            Cabochon(gold,-.14f,.914f,.152f,.012f,.015f,.005f);
            Tails(a,coat,hem,gold,lining,mail);
            for(int side=0;side<2;side++)
            {
                TravelBoots(side,leather,ink,steel,gold,mail);
                Sleeves(side,skin,coat,hem,lining,leather,steel,gold,jewel,mail,parade,silk,school);
            }
            surface=3;
        }

        void Tails(Traveler a,int coat,int hem,int gold,int lining,bool mail)
        {
            // The reverse is a separate cloth surface so that the lining shows when
            // the cloak lifts. Border strips follow the same folds as the body.
            bool longCoat=a.outfit==1 || a.school==0 || a.school==2 || a.school==4;
            bool split=a.school==5 || a.school==7 || a.school==9;
            float drop=longCoat?1.201f:split?.714f:mail?.873f:1.007f;
            float flare=longCoat?.355f:split?.253f:.319f;
            joint=12;
            Vector3 Drape(float u,float v)
            {
                float t=1-v;
                float width=Mathf.Lerp(.144f,flare,t)+.016f*Mathf.Sin(t*6);
                float wave=Mathf.Cos(u*Mathf.PI*5+.34f*t)*(.009f+.017f*t);
                float edge=split?.112f*(1-Mathf.Abs(u)):.127f*u*u;
                float depth=.101f+.044f*Mathf.Sin(2.5f*t)+.128f*t*t;
                return V(u*width,1.408f-drop*t+edge*t*t+.008f*t*Mathf.Cos(u*13),
                    -depth+wave+.042f*u*u);
            }
            void Cloth(int color,int material,bool front,float left,float right,float low,float high,int cols,int rows)
            {
                surface=material;
                for(int r=0;r<=rows;r++)
                {
                    float v=Mathf.Lerp(low,high,r/(float)rows);
                    for(int j=0;j<=cols;j++)
                    {
                        float u=Mathf.Lerp(left,right,j/(float)cols);
                        var p=Drape(u,v);
                        int k=AddPoint(p+V(0,0,front?.002f:0),color);
                        if(r==0 || j==0)continue;
                        int a0=k-cols-2, b0=a0+1, c0=k-1;
                        if(front) { Tri(a0,b0,c0);Tri(b0,k,c0); }
                        else { Tri(a0,c0,b0);Tri(b0,c0,k); }
                    }
                }
            }
            for(int face=0;face<2;face++)
            {
                bool inner=face==0;
                Cloth(hem,0,inner,-1,1,0,.019f,40,1);
                Cloth(gold,2,inner,-1,1,.019f,.032f,40,1);
                Cloth(hem,0,inner,-1,1,.032f,.056f,40,1);
                Cloth(gold,2,inner,-1,1,.056f,.06f,40,1);
                Cloth(inner?lining:coat,0,inner,-.95f,.95f,.06f,1,38,14);
                Cloth(gold,2,inner,-1,-.95f,.06f,1,1,14);
                Cloth(gold,2,inner,.95f,1,.06f,1,1,14);
            }
            // A compass rose stitched into the centre of the back. Sample the
            // underlying pleats along each ray, including the raised central seam.
            surface=2;
            int rays=a.school==0?8:a.school==4?6:a.school==9?5:4;
            for(int n=0;n<rays;n++)
            {
                float angle=2*Mathf.PI*n/rays, dx=Mathf.Sin(angle),dy=Mathf.Cos(angle);
                float length=n==0?.115f:n*2==rays?.177f:.091f;
                for(int i=0;i<=12;i++)
                {
                    float t=i/12f, r=.015f+length*t;
                    float width=.003f+.023f*(1-t)*(1-t);
                    for(int edge=-1;edge<=1;edge+=2)
                    {
                        var p=Drape((dx*r+edge*dy*width)/.218f,
                            .692f+(dy*r-edge*dx*width)/drop);
                        int k=AddPoint(p-V(0,0,.004f),gold);
                        if(edge==1 && i>0) { Tri(k-3,k-1,k-2);Tri(k-2,k-1,k); }
                    }
                }
            }

            joint=0;
            float tip=longCoat?.575f:mail?.639f:.724f;
            Tailor(coat,0,32,(.786f,0,0,.203f,.136f),(.866f,0,0,.192f,.132f),
                (.949f,0,0,.167f,.119f),(.976f,0,0,.157f,.115f));
            Tailor(hem,0,32,(.771f,0,0,.208f,.139f),(.797f,0,0,.204f,.138f));
            Tailor(gold,2,32,(.788f,0,0,.208f,.141f),(.798f,0,0,.206f,.14f));
            Tailor(lining,0,12,(tip,0,.145f,.004f,.004f),(tip+.063f,0,.138f,.074f,.017f),
                (.85f,0,.128f,.082f,.021f),(.965f,0,.107f,.069f,.016f));
            surface=2;
            for(int side=-1;side<=1;side+=2)
            {
                Piping(gold,.005f,V(0,tip,.151f),V(side*.068f,tip+.065f,.148f),
                    V(side*.074f,.851f,.14f),V(side*.063f,.965f,.119f));
                Piping(gold,.003f,V(0,tip+.063f,.157f),V(side*.033f,tip+.104f,.157f),
                    V(0,tip+.154f,.151f));
            }
            Cabochon(gold,0,tip+.109f,.156f,.014f,.025f,.005f);
        }

        void TravelBoots(int side,int leather,int ink,int steel,int gold,bool mail)
        {
            float s=side*2-1, x=s*.09f;
            int hide=Shade(leather,1.27f);
            joint=8+side;
            Tailor(ink,0,16,(.455f,x,.009f,.052f,.059f),(.491f,x,.012f,.06f,.067f),
                (.573f,x,.011f,.065f,.075f),(.679f,x,0,.079f,.087f),
                (.791f,x,-.004f,.084f,.094f),(.899f,x,-.005f,.079f,.09f),
                (.943f,x,0,.064f,.08f));
            Tailor(leather,1,16,(.551f,x,.012f,.069f,.078f),(.579f,x,.011f,.07f,.079f));
            surface=2;
            Cabochon(gold,x+s*.036f,.566f,.081f,.01f,.012f,.005f);
            joint=10+side;
            Tailor(leather,1,16,(.066f,x,0,.047f,.063f),(.128f,x,-.006f,.049f,.061f),
                (.177f,x,-.003f,.046f,.05f),(.243f,x,-.006f,.052f,.057f),
                (.323f,x,-.014f,.068f,.077f),(.386f,x,-.007f,.067f,.073f),
                (.459f,x,.004f,.058f,.062f),(.502f,x,.01f,.055f,.06f));
            Tailor(mail?steel:hide,mail?2:1,16,(.388f,x,-.005f,.071f,.078f),
                (.425f,x,0,.078f,.079f),(.445f,x,.003f,.076f,.077f));
            Tailor(gold,2,16,(.428f,x,.001f,.079f,.082f),(.439f,x,.002f,.079f,.082f));
            if(mail)
            {
                Orb(steel,x,.485f,.059f,.062f,.072f,.042f);
                Cabochon(gold,x,.486f,.097f,.029f,.045f,.009f);
                Cabochon(ink,x,.487f,.105f,.015f,.024f,.004f);
            }
            Tailor(mail?steel:hide,mail?2:1,16,(.155f,x,.029f,.026f,.033f),
                (.186f,x,.037f,.04f,.032f),(.245f,x,.04f,.047f,.035f),
                (.313f,x,.035f,.058f,.045f),(.375f,x,.038f,.058f,.044f),
                (.408f,x,.049f,.045f,.043f),(.427f,x,.061f,.009f,.031f));
            surface=2;
            Piping(gold,.0045f,V(x,.421f,.097f),V(x,.385f,.092f),
                V(x,.311f,.083f),V(x,.214f,.076f),V(x,.154f,.066f));
            for(int i=-1;i<=1;i+=2)
            {
                Piping(gold,.003f,V(x,.281f,.082f),V(x+i*.026f,.328f,.079f),
                    V(x+i*.039f,.376f,.066f),V(x+i*.046f,.384f,.052f));
                Piping(gold,.003f,V(x,.187f,.073f),V(x+i*.017f,.208f,.074f),
                    V(x+i*.028f,.244f,.071f),V(x+i*.035f,.312f,.074f),
                    V(x+i*.043f,.337f,.069f),V(x+i*.052f,.355f,.058f));
                Piping(gold,.0028f,V(x,.321f,.084f),V(x+i*.02f,.355f,.083f),
                    V(x+i*.018f,.378f,.085f),V(x,.408f,.095f));
            }
            Cabochon(gold,x,.363f,.085f,.01f,.02f,.005f);
            Tailor(hide,1,16,(.133f,x,0,.057f,.068f),(.157f,x,-.002f,.054f,.064f));
            surface=2;
            Cabochon(gold,x,.145f,.068f,.017f,.014f,.005f);
            // Shape the last from heel to toe. The instep falls away before the
            // ball of the foot, and the toe lifts and narrows towards the inside.
            void Last(int color,int finish,params (float z,float w,float lo,float hi)[] profile)
            {
                surface=finish;
                const int count=20;
                int first=verts.Count;
                foreach(var p in profile)
                {
                    float shift=.014f*s*Mathf.Clamp01((p.z-.068f)/.121f);
                    for(int n=0;n<count;n++)
                    {
                        float angle=n*2*Mathf.PI/count;
                        float h=Mathf.Sin(angle);
                        float y=Mathf.Lerp(p.lo,p.hi,h<0?.18f*(1+h):.18f+.82f*h);
                        AddPoint(V(x-shift+p.w*Mathf.Cos(angle),y,p.z),color);
                    }
                }
                int end=first+(profile.Length-1)*count;
                for(int i=0;i<count;i++)
                {
                    int j=(i+1)%count;
                    for(int k=first;k<end;k+=count)
                    {
                        Tri(k+i,k+j,k+count+i);
                        Tri(k+j,k+count+j,k+count+i);
                    }
                    if(i>0 && i<count-1)
                    {
                        Tri(first,first+j,first+i);
                        Tri(end,end+i,end+j);
                    }
                }
            }
            Tailor(ink,1,16,(0,x,-.024f,.046f,.049f),(.026f,x,-.023f,.049f,.052f));
            Last(ink,1,(-.081f,.012f,.019f,.034f),(-.064f,.044f,.015f,.036f),
                (-.032f,.055f,.016f,.037f),(.026f,.049f,.017f,.039f),
                (.059f,.053f,.007f,.038f),(.099f,.061f,0,.034f),
                (.137f,.057f,0,.032f),(.168f,.045f,.004f,.034f),
                (.188f,.027f,.009f,.037f),(.198f,.008f,.018f,.035f));
            Last(leather,1,(-.076f,.012f,.026f,.071f),(-.062f,.04f,.025f,.106f),
                (-.035f,.051f,.025f,.13f),(.016f,.048f,.026f,.147f),
                (.061f,.05f,.026f,.122f),(.087f,.054f,.025f,.096f),
                (.109f,.056f,.024f,.082f),(.135f,.052f,.022f,.071f));
            Last(mail?steel:hide,mail?2:1,(.119f,.056f,.022f,.082f),
                (.143f,.051f,.022f,.077f),(.169f,.041f,.024f,.069f),
                (.186f,.025f,.027f,.057f),(.193f,.009f,.031f,.046f));
            Last(mail?gold:ink,mail?2:1,(.112f,.057f,.023f,.083f),
                (.117f,.058f,.023f,.086f),(.122f,.057f,.022f,.083f));
            surface=2;
            for(int i=-1;i<=1;i+=2)
                Piping(gold,.003f,V(x+.031f*i,.103f,.061f),V(x+.02f*i,.1f,.078f),
                    V(x,.093f,.097f));
        }

        void Sleeves(int side,int skin,int coat,int hem,int lining,int leather,int steel,
            int gold,int jewel,bool mail,bool parade,bool silk,int school)
        {
            float s=side*2-1;
            bool plate=mail || school==1 && side==0;
            bool wing=parade || school==2 || school==6 || school==7;
            bool spur=school==8 || school==3 || school==1 && side==0;
            int cuff=plate?steel:silk?coat:leather;
            int material=plate?2:silk?0:1;
            joint=4+side;
            Tailor(silk?lining:coat,0,16,(1.045f,.25f*s,0,.043f,.044f),
                (1.082f,.249f*s,-.003f,.05f,.05f),(1.145f,.238f*s,0,.055f,.059f),
                (1.23f,.221f*s,.003f,.065f,.069f),(1.271f,.219f*s,0,.072f,.079f),
                (1.295f,.215f*s,0,.077f,.082f),
                (1.37f,.19f*s,0,.073f,.076f),(1.406f,.179f*s,0,.052f,.058f));
            Tailor(hem,0,14,(1.148f,.237f*s,0,.059f,.064f),
                (1.181f,.231f*s,0,.065f,.069f));
            Tailor(gold,2,14,(1.17f,.233f*s,0,.065f,.07f),
                (1.179f,.231f*s,0,.066f,.07f));
            if(plate)
            {
                // Each lame tucks into the shoulder cap and floats free at its lip.
                for(int i=0;i<3;i++)
                {
                    float x=s*(.231f-.005f*i),y=1.209f+i*.036f,w=.074f+.008f*i;
                    Tailor(i==1?Shade(steel,.77f):steel,2,16,(y,x,0,w,w+.005f),
                        (y+.015f,x,0,w+.002f,w+.007f),(y+.062f,x-.012f*s,0,w-.015f,w-.011f));
                    Tailor(gold,2,16,(y-.003f,x,0,w+.001f,w+.007f),
                        (y+.005f,x,0,w+.003f,w+.009f));
                }
            }
            float width=plate?.107f:silk?.091f:.087f;
            float shoulder=.217f*s;
            int mantle=plate?steel:parade?lining:coat;
            Tailor(hem,0,24,(1.254f,.221f*s,0,width-.019f,width-.014f),
                (1.267f,.222f*s,0,width-.009f,width-.005f),
                (1.285f,.223f*s,0,width,width+.006f),(1.31f,.222f*s,0,width+.003f,width+.01f));
            Tailor(mantle,plate?2:0,24,(1.293f,.223f*s,0,width+.001f,width+.008f),
                (1.334f,shoulder,0,width+.002f,width+.01f),
                (1.363f,.209f*s,0,width-.001f,width+.006f),
                (1.394f,.193f*s,0,width-.01f,width-.003f),
                (1.414f,.181f*s,0,width-.02f,width-.016f),
                (1.425f,.167f*s,0,width-.037f,width-.033f),
                (1.429f,.16f*s,0,.026f,.026f));
            Tailor(gold,2,24,(1.284f,.223f*s,0,width+.002f,width+.008f),
                (1.289f,.223f*s,0,width+.005f,width+.012f),
                (1.298f,.222f*s,0,width+.006f,width+.013f),
                (1.302f,.221f*s,0,width+.004f,width+.011f));
            Tailor(gold,2,24,(1.312f,.221f*s,0,width+.004f,width+.012f),
                (1.316f,.22f*s,0,width+.004f,width+.012f));
            for(int k=-1;k<=1;k+=2)
            {
                Piping(gold,.004f,V(shoulder,1.307f,width+.014f),
                    V(shoulder+k*.021f,1.32f,width+.012f),
                    V(shoulder+k*.032f,1.339f,width+.009f),
                    V(.209f*s+k*.033f,1.366f,width+.004f),
                    V(.202f*s+k*.023f,1.387f,width+.001f),
                    V(.185f*s,1.411f,width-.008f));
            }
            Piping(gold,.003f,V(.254f*s,1.32f,width+.005f),V(.258f*s,1.341f,width+.002f),
                V(.263f*s,1.351f,width-.005f),V(.276f*s,1.352f,width-.015f),
                V(.28f*s,1.344f,width-.018f),V(.274f*s,1.335f,width-.009f));
            Cabochon(gold,shoulder,1.35f,width+.012f,.021f,.035f,.01f);
            surface=5;
            Cabochon(jewel,shoulder,1.35f,width+.019f,.013f,.023f,.009f);
            if(wing || spur)
            {
                // The plumes lie behind the cap, with a visible raised metal spine.
                int count=parade?4:wing?3:2;
                for(int i=0;i<count;i++)
                {
                    float x=s*(.255f+i*.013f),y=1.348f-i*.017f,z=-.061f+.032f*i;
                    Vector3 root=V(x,y,z);
                    Vector3 bend=root+V(.036f*s,.053f,-.016f);
                    Vector3 tip=root+V((wing?.1f:.074f)*s,
                        (parade?.189f:wing?.139f:.105f)-i*.019f,-.059f+.013f*i);
                    surface=spur?2:0;
                    int plume=spur?steel:i%2==0?lining:coat;
                    Ring(plume,root,bend,.024f,.031f,.57f,8);
                    Ring(plume,bend,tip,.031f,.001f,.57f,8);
                    surface=2;
                    Ring(gold,bend+V(0,0,.016f),tip,.006f,.001f,1,6);
                }
            }

            joint=6+side;
            Tailor(hem,0,16,(.85f,.265f*s,.004f,.029f,.031f),
                (.93f,.26f*s,0,.043f,.045f),(1.015f,.254f*s,0,.052f,.054f),
                (1.08f,.249f*s,-.003f,.051f,.05f),(1.119f,.243f*s,0,.046f,.048f));
            float lip=silk?.086f:plate?.069f:.062f;
            Tailor(cuff,material,16,(.863f,.265f*s,.003f,.04f,.041f),
                (.903f,.262f*s,0,.044f,.047f),(.976f,.258f*s,0,.055f,.058f),
                (1.027f,.253f*s,-.002f,lip,lip),(1.044f,.252f*s,-.002f,lip-.002f,lip-.003f));
            Tailor(gold,2,16,(1.03f,.253f*s,-.002f,lip+.002f,lip+.002f),
                (1.043f,.252f*s,-.002f,lip,lip));
            Tailor(leather,1,16,(.833f,.265f*s,.007f,.032f,.039f),
                (.847f,.265f*s,.006f,.037f,.041f),(.876f,.264f*s,.004f,.042f,.044f));
            Tailor(gold,2,16,(.852f,.265f*s,.005f,.04f,.044f),
                (.859f,.265f*s,.005f,.043f,.046f),(.867f,.265f*s,.004f,.043f,.046f));
            Tailor(gold,2,16,(.88f,.264f*s,.004f,.044f,.047f),
                (.885f,.264f*s,.004f,.044f,.047f));
            for(int k=-1;k<=1;k+=2)
            {
                Piping(gold,.004f,V(.265f*s,.863f,.05f),
                    V(.262f*s+k*.019f,.93f,.049f),V(.26f*s+k*.02f,.974f,.056f),
                    V(.254f*s,1.04f,lip+.002f));
                Piping(gold,.0027f,V(.265f*s,.889f,.053f),V(.261f*s+k*.029f,.939f,.044f),
                    V(.26f*s+k*.034f,.96f,.044f),V(.258f*s+k*.032f,.981f,.05f),
                    V(.255f*s+k*.008f,1.032f,lip+.002f));
            }
            Cabochon(gold,.265f*s,.85f,.049f,.012f,.016f,.004f);
            Cabochon(gold,.259f*s,.965f,.058f,.011f,.023f,.006f);
            // Four folded fingers follow the curve of the palm. The thumb bends
            // inwards from the near side of the hand, clear of the index finger.
            float hand=.265f*s;
            Tailor(leather,1,16,(.76f,hand,.015f,.017f,.034f),
                (.784f,hand,.014f,.026f,.042f),(.814f,hand,.012f,.028f,.04f),
                (.833f,hand,.008f,.031f,.038f),(.856f,hand,.005f,.033f,.036f));
            int glove=mail?leather:skin;
            for(int f=0;f<4;f++)
            {
                float z=.044f-f*.019f;
                float length=f==1?.085f:f==0?.079f:f==2?.078f:.065f;
                float middle=.781f-length*.49f,bottom=.781f-length;
                Tailor(leather,1,8,(middle,hand-.002f*s,z+.002f,.01f,.01f),
                    (.769f,hand,z,.012f,.011f),(.781f,hand,z,.011f,.009f));
                Tailor(glove,mail?1:3,8,(bottom,hand-.023f*s,z+.005f,.003f,.004f),
                    (bottom+.005f,hand-.02f*s,z+.005f,.008f,.007f),
                    (.781f-length*.79f,hand-.01f*s,z+.004f,.01f,.009f),
                    (middle+.004f,hand-.002f*s,z+.002f,.0099f,.0095f));
            }
            var thumb=V(hand-.024f*s,.789f,.057f);
            surface=1;
            Ring(leather,V(hand-.012f*s,.822f,.036f),thumb,.018f,.013f,1,9);
            surface=mail?1:3;
            Ring(glove,thumb,V(hand-.029f*s,.759f,.053f),.013f,.009f,1,9);
        }
    }
}
