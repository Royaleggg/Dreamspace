using UnityEngine;

namespace Dreamspace.Npcs
{
    public sealed partial class NpcAppearance
    {
        partial class Tailor
        {
            const int Gold = 0xf5bc5a, Brass = 0xb67838, Silver = 0xaccbde, Steel = 0x57748c;
            const int Ink = 0x231e2e, Leather = 0x6b392b, Parchment = 0xffedcb;
            const int Pearl = 0xfff7df, Aqua = 0x95fff3, Violet = 0xcb80ff;
            readonly int clothColor, hair, skin, stone, trim, edge, shade;
            readonly string id;
            readonly bool longHair, hood, beard, ghost, armor, skirt;
            static readonly int[] Sides = { -1,1 };

            internal Tailor(string id)
            {
                this.id = id;
                (clothColor,hair,skin,stone) = id switch {
                    "sera"  => (0x214175,0xf5ebd4,0xcd8764,0x69cdff),
                    "mara"  => (0x2c7856,0x542e28,0xb3603d,0x9ad56f),
                    "pip"   => (0xb8572b,0xe27628,0xeaa16b,0x72dce3),
                    "tess"  => (0x723371,0x2b1a3d,0xda9575,0xf39bd3),
                    "bol"   => (0x345d99,0xffcc73,0xf1a977,0xf9df9d),
                    "dusk"  => (0x282638,0x211b25,0xb6653e,0xf4ad36),
                    "kleen" => (0x932436,0x202336,0xb77851,Violet),
                    "bor"   => (0x844733,0xcb4f20,0xd88856,0x7df6ff),
                    "van"   => (0x2d5686,0xffeacb,0xb37651,0x82e5ff),
                    "king"  => (0x86283e,0x432722,0xcd885a,0xf34b48),
                    "vela"  => (0x0b6356,0xefe1ca,0x874837,0x4ce5a3),
                    "cain"  => (0x642038,0xf7d993,0xeab28d,0xe64856),
                    "less"  => (0x345363,0x132e3d,0x82bdba,Aqua),
                    "iss"   => (0x4a929a,0xc0fff3,0x8ce3d8,0xdcfff8),
                    "lyra"  => (0x277899,0x4cc9de,0xebb89f,0x86f7ff),
                    "ayl"   => (0xa94232,0x9a3822,0xb56a40,0xa8e3cb),
                    "sorel" => (0xe2d5b8,0x77748a,0xcf9575,0xb12244),
                    "miner" => (0x365566,0x361e24,0x9c5032,0xffb74d),
                    "wood"  => (0x922e28,0x70381a,0xcd8356,0x9ce9b5),
                    "fish"  => (0x236680,0x192035,0x99543f,0x5de5ce),
                    "farm"  => (0x53692b,0xaa5531,0xe1925f,0xe9ca45),
                    "alch"  => (0x493773,0x94bdac,0x743f33,0x83f99f),
                    "carp"  => (0x21594d,0xb04229,0xeaae89,0xe4b53b),
                    "guide" => (0x257455,0x4c2d23,0xb36441,0xffd353),
                    "cook"  => (0xb94141,0x5e2f23,0xaa623f,0xffe9b8),
                    "crier" => (0xd15621,0xe5af69,0xe2a581,0x93d4cb),
                    "clerk" => (0x344264,0x413235,0xa46042,0x6eb8c8),
                    "press" => (0x774051,0x29192a,0xad6d51,0xffb37a),
                    "chronus" => (0x32335d,0xe7e1ce,0xb47a4d,0xf9ce66),
                    "silens" => (0xc27031,0x56252b,0x97533a,0xdba788),
                    "vesper" => (0x372448,0x110c19,0x110c19,0xd38bff),
                    _       => (0x41656c,0x492e24,0xd39566,0xe79369)
                };
                longHair = id is "sera" or "mara" or "tess" or "vela" or "lyra" or "ayl" or "cain" or "fish" or "alch" or "press";
                beard = id is "sera" or "king" or "bor" or "van" or "sorel" or "wood" or "chronus";
                hood = id is "dusk" or "less" or "vesper";
                ghost = id is "less" or "iss";
                armor = id is "bol" or "kleen";
                skirt = longHair && id != "ayl" && id != "cain" || id is "sorel" or "van" or "less" or "cook" or "silens" or "chronus" or "vesper";
                trim = ghost ? Aqua : id switch {
                    "sorel" => 0xa43a46, "vesper" => 0xcc9fd2, "silens" => 0x912d21,
                    "miner" or "fish" or "bol" or "kleen" => Silver, "cook" or "crier" or "clerk" => Pearl,
                    "carp" or "wood" or "farm" => 0xd59654, _ => Gold
                };
                shade = Tint(skin,.74f);
                edge = Tint(clothColor,.61f);
            }

            static int Tint(int rgb,float f)
            {
                int Scale(int x) => Mathf.Min(255,(int)((x & 255)*f));
                return (Scale(rgb>>16)<<16) | (Scale(rgb>>8)<<8) | Scale(rgb);
            }

            // Build the eyelids, lashes and irises on the curved face. The eye joint
            // compresses this thin surface on a blink, without moving a sphere through the skin.
            int Vertex(Vector3 p, int color)
            {
                int index = vertices.Count;
                vertices.Add(p);
                weights.Add(new BoneWeight { boneIndex0 = (int)joint, weight0 = 1 });
                uv.Add(Swatch(color));
                return index;
            }

            void Quad(int a, int b, int c, int d)
            {
                triangles.Add(a); triangles.Add(b); triangles.Add(c);
                triangles.Add(a); triangles.Add(c); triangles.Add(d);
            }

            float cheek, jaw;
            Vector3 Surface(float x,float y,float bias)
            {
                float t = Mathf.InverseLerp(1.408f,1.48f,y);
                float a = Mathf.Lerp(jaw,cheek,t);
                float b = Mathf.Lerp(.146f,.163f,t);
                return V(x,y,b*Mathf.Sqrt(Mathf.Max(0,1-x*x/(a*a)))+bias);
            }

            void Stripe(int color, float x0,float x1,float y0,float y1,float arch,
                float radius,float bias, bool oval = false)
            {
                for(int k=0;k<=12;k++)
                {
                    float t=k/12f, x=Mathf.Lerp(x0,x1,t);
                    float f=4*t*(1-t), y=Mathf.Lerp(y0,y1,t)+arch*f;
                    float h=radius*(oval?Mathf.Sqrt(f):f)*.96f+.0003f;
                    int p = Vertex(Surface(x,y-h,bias),color);
                    Vertex(Surface(x,y+h,bias),color);
                    if(k>0) Quad(p-2,p,p+1,p-1);
                }
            }

            void Expression(int s)
            {
                float incline = id switch {
                    "kleen" or "king" or "ayl" or "sorel" or "dusk" or "wood" or "miner" => .011f,
                    "iss" or "less" or "mara" or "farm" or "silens" => -.007f, _ => .003f
                };
                int eye = ghost ? Aqua : id switch {
                    "kleen" or "vela" or "dusk" or "lyra" or "alch" => stone,
                    "sera" or "bol" or "van" or "crier" or "fish" => 0x407698,
                    "mara" or "ayl" or "carp" or "press" => 0x518064, _ => 0x804226
                };
                int ink = ghost?0x1c4552:0x281925;
                float rise = (id is "tess" or "press" or "crier") && s>0 ? .012f : 0;
                float x = s*cheek*.385f, width = cheek*.222f;
                float height = beard || id is "kleen" or "less" or "dusk" ? .011f : .0165f;
                int brow = Tint(hair,beard?.68f:.49f);
                float start=1.543f-incline+rise, end=1.54f+incline+rise;
                Stripe(brow,x-.052f,x+.052f,s>0?start:end,s>0?end:start,.011f,beard?.0125f:.009f,.005f);
                if(beard) Stripe(Tint(hair,.85f),x-.045f,x+.045f,s>0?start:end,s>0?end:start,.016f,.004f,.006f);
                if (id is "iss" or "silens")
                {
                    Stripe(ink,x-width,x+width,1.501f,1.501f,id=="iss"?.009f:-.005f,.0058f,.004f);
                    return;
                }
                float y=1.505f, tilt=incline*s*.42f;
                joint=Joint.Eyes;
                Stripe(ink,x-width-.003f,x+width+.003f,y-tilt,y+tilt,.0025f,height+.0038f,.0023f);
                Stripe(ghost?0xcfece6:0xffeddb,x-width,x+width,y-tilt,y+tilt,0,height,.0034f);
                x*=.971f;
                Stripe(eye,x-.014f,x+.014f,y,y,0,height,.0047f,true);
                Stripe(ink,x-.0085f,x+.0085f,y+.001f,y+.001f,0,height*.86f,.0058f,true);
                Stripe(Pearl,x-.009f,x-.001f,y+.005f,y+.005f,0,.0036f,.0066f,true);
                if (longHair)
                    Stripe(ink,x+s*.028f-.014f,x+s*.028f+.014f,y+.007f-s*.003f,y+.007f+s*.003f,0,.0033f,.0048f);
                joint=Joint.Head;
            }

            // The local portrait has extra resolution around the eyelids and mouth.
            // Fit the skull over the neck while allowing braids to fall over the collar.
            void Face()
            {
                int first=vertices.Count;
                SculptFace();
                for(int i=first;i<vertices.Count;i++)
                {
                    Vector3 p=vertices[i];
                    float fall=Mathf.InverseLerp(1.42f,1.14f,p.y);
                    float width=Mathf.Lerp(id=="bor"?.563f:.566f,.93f,fall);
                    float y=1.594f+(id=="bor"?.752f:.68f)*(p.y-1.505f);
                    vertices[i]=V(p.x*width,y,p.z*Mathf.Lerp(.65f,1.14f,fall));
                }
            }

            void SculptFace()
            {
                joint = Joint.Head;
                if (id=="vesper")
                {
                    Bead(0x06040d,0,1.538f,.023f,.176f,.206f,.139f,0,18);
                    Cowl();
                    return;
                }
                cheek = id switch {
                    "bor" or "cook" or "wood" or "farm" => .178f,
                    "less" or "iss" or "press" or "van" => .154f, _ => .164f
                };
                jaw = id switch {
                    "bor" or "wood" or "king" or "kleen" or "bol" => .134f,
                    "vela" or "tess" or "ayl" or "fish" or "press" => .102f,
                    "iss" or "less" or "lyra" => .094f, _ => .118f
                };
                Rings(skin,Vector3.zero,Quaternion.identity,40,
                    V(jaw*.34f,1.361f,.1f),V(jaw*.61f,1.373f,.134f),V(jaw,1.408f,.146f),
                    V(Mathf.Lerp(jaw,cheek,.44f),1.44f,.1535f),V(cheek,1.48f,.163f),
                    V(cheek*.981f,1.506f,.162f),V(cheek,1.535f,.164f),V(cheek,1.57f,.163f),
                    V(.159f,1.619f,.16f),V(.154f,1.666f,.147f),V(.112f,1.707f,.114f),V(.057f,1.729f,.062f));
                foreach(int s in Sides)
                {
                    Bead(skin,s*cheek,1.484f,.004f,.026f,.045f,.025f,-s*16);
                    Bead(shade,s*(cheek+.009f),1.49f,.018f,.012f,.026f,.01f,-s*16);
                    if (id == "lyra")
                    {
                        for(int i=0;i<4;i++)
                            Rod(i%2==0?Aqua:hair,V(.169f*s,1.47f,.014f),
                                V((.265f-.009f*i)*s,1.548f-i*.031f,.01f),.024f,.002f);
                    }
                    if (id is "tess" or "lyra" or "vela" or "cain" or "ayl" or "press" or "alch")
                    {
                        Rod(trim,V(.169f*s,1.46f,.027f),V(.199f*s,1.4f,.07f),.004f);
                        Gem(stone,.199f*s,1.394f,.07f,.014f);
                    }
                    if (id is "pip" or "mara" or "carp" or "farm")
                        for(int i=0;i<5;i++)
                        {
                            Vector3 p = Surface((.063f+.011f*i)*s,1.467f+i%2*.009f,.0013f);
                            Bead(shade,p.x,p.y,p.z,.0028f,.0025f,.0025f);
                        }
                    if (id=="ayl" || id=="less" || id=="miner")
                        for (int i=0;i<2;i++) Stripe(id=="ayl"?Pearl:shade,.1f*s-.025f,.1f*s+.025f,
                            1.468f-i*.011f-.004f*s,1.468f-i*.011f+.004f*s,0,.0038f,.0025f);
                    Expression(s);
                    if (id=="van" || id=="clerk") Lens(s*.069f,1.507f,.183f,.048f,false);
                    if (id=="pip") Lens(s*.078f,1.65f,.192f,.067f,true);
                }
                // Nose bridge narrows to the brow, with an inset lower plane at the tip.
                float nose=beard||Strong?.026f:.021f;
                Rings(skin,V(0,1.457f,.154f),Quaternion.identity,16,
                    V(.012f,-.009f,.012f),V(nose,-.002f,.026f),V(nose*.85f,.007f,nose*1.63f),
                    V(.016f,.033f,.024f),V(.014f,.071f,.012f),V(.019f,.086f,.008f));
                Bead(Tint(skin,1.19f),0,1.465f,.154f+nose*1.58f,.009f,.005f,.003f);
                foreach(int s in Sides)
                {
                    Bead(skin,s*nose*.89f,1.459f,.165f,.012f,.01f,.013f);
                    Bead(Tint(shade,.79f),s*nose*.74f,1.453f,.178f,.007f,.0035f,.004f);
                    Sweep(shade,V(s*.009f,1.452f,.181f),V(s*nose,1.444f,.172f),
                        V(s*.031f,1.464f,.164f),.003f,.003f);
                    if(beard || id=="silens")
                        Stripe(Tint(skin,.76f),s*.101f-.027f,s*.101f+.027f,1.487f,1.486f,-.005f,.0024f,.0034f);
                }
                float expression = id switch {
                    "pip" or "bol" or "iss" or "cook" or "guide" or "crier" => .012f,
                    "tess" or "mara" or "lyra" or "sera" or "fish" or "alch" => .006f,
                    "less" or "king" or "sorel" or "miner" or "wood" => -.004f, _ => .001f
                };
                // Keep the lower lip full at speaking distance. Silens never articulates.
                if(id!="silens") joint = Joint.Mouth;
                float h=1.422f+expression, lip=beard?.046f:.049f;
                int blush=ghost?0x5b999e:Slender?0x9a413e:Tint(skin,.71f);
                Stripe(blush,-lip,lip,h,h,-expression,.011f,.005f);
                Stripe(ghost?0x264759:0x431b24,-lip-.002f,lip+.002f,h,h,-expression,.0056f,.0075f);
                Stripe(ghost?Aqua:Tint(skin,1.11f),-.02f,.02f,1.415f,1.415f,-.002f,.0023f,.008f);
                if(id=="pip" || id=="cook" || id=="crier")
                    Stripe(Pearl,-.032f,.032f,h-.005f,h-.005f,-.006f,.0036f,.009f);
                joint = Joint.Head;
                Hair();
                if (hood) Cowl();
                TradeHat();

                if (id is "sera" or "king" or "bor" or "lyra" or "pip")
                {
                    Band(id=="pip"?Leather:trim,1.586f,.20f,.193f,.032f);
                    if (id != "pip") Gem(stone,0,1.599f,.198f,.027f);
                    if (id is "sera" or "lyra" or "king")
                        foreach(int s in Sides)
                        {
                            Sweep(trim,V(0,1.578f,.198f),V(.115f*s,1.65f,.194f),V(.178f*s,1.64f,.099f),.007f,.006f);
                            for(int i=1;i<5;i++) Gem(trim,i*s*.031f,1.587f+i*.006f,.192f-i*i*.0024f,.007f);
                        }
                    if (id == "king")
                    {
                        Band(Brass,1.615f,.206f,.201f,.061f,.015f);
                        Band(Gold,1.663f,.224f,.219f,.026f);
                        for(int i=0;i<10;i++)
                        {
                            float a=i*Mathf.PI*.2f;
                            Rod(Gold,V(.207f*Mathf.Sin(a),1.665f,.207f*Mathf.Cos(a)),
                                V(.246f*Mathf.Sin(a),i==0?1.86f:1.79f,.246f*Mathf.Cos(a)),.061f,.004f,4);
                        }
                        Gem(stone,0,1.7f,.247f,.031f);
                    }
                    if (id == "lyra")
                        for (int i=-2;i<=2;i++) Bead(Pearl,i*.048f,1.618f,.192f-.007f*i*i,.015f,.018f,.015f);
                }
                if (id=="clerk") Rod(Gold,V(-.024f,1.514f,.183f),V(.024f,1.514f,.183f),.004f);
                if (id=="van")
                {
                    Rod(Gold,V(-.022f,1.514f,.183f),V(.022f,1.514f,.183f),.004f);
                    foreach (int s in Sides)
                    {
                        Rod(stone,V(.025f*s,1.621f,.177f),V(.086f*s,1.665f,.146f),.005f);
                        Rod(stone,V(.103f*s,1.61f,.143f),V(.086f*s,1.665f,.146f),.006f);
                    }
                }
                if (id=="kleen" || id=="van")
                {
                    Gem(id=="kleen"?0x782da1:0x3274ac,0,1.609f,.178f,.027f);
                    Gem(stone,0,1.609f,.192f,.017f);
                    Gem(Pearl,0,1.609f,.2f,.008f);
                }
                if(id=="sorel")
                {
                    Band(clothColor,1.588f,.195f,.187f,.198f,-.029f);
                    Band(trim,1.591f,.20f,.192f,.034f);
                    Band(clothColor,1.78f,.167f,.17f,.202f,-.157f);
                    Rod(Gold,V(0,1.63f,.191f),V(0,1.924f,.104f),.014f);
                    Gem(stone,0,1.716f,.186f,.029f);
                }
                if(id=="mara")
                {
                    for(int i=0;i<6;i++)
                    {
                        float a=i*Mathf.PI/3;
                        Bead(Pearl,-.174f+Mathf.Sin(a)*.037f,1.641f+Mathf.Cos(a)*.037f,.152f,.019f,.039f,.013f,-i*60);
                    }
                    Bead(Gold,-.174f,1.641f,.173f,.023f,.024f,.012f);
                }
            }

            void Lens(float x,float y,float z,float r,bool goggles)
            {
                if (goggles)
                {
                    Bead(Leather,x,y,z-.017f,r*1.1f,r*1.1f,.051f,0,12);
                    Bead(0x204359,x,y,z+.013f,r,r,.011f,0,12);
                    Rod(Aqua,V(x-r*.55f,y,z+.025f),V(x,y+r*.5f,z+.025f),.005f);
                    z += .023f;
                }
                Vector3 Point(int i) => V(x+r*Mathf.Cos(i*Mathf.PI/7f),y+r*Mathf.Sin(i*Mathf.PI/7f),z);
                for(int i=0;i<14;i++) Rod(Gold,Point(i),Point(i+1),goggles?.011f:.004f,-1f,4);
            }

            // Tapered locks and fabric folds follow a quadratic arc in the portrait plane.
            void Sweep(int color,Vector3 a,Vector3 control,Vector3 b,float breadth,float depth,float end=.03f)
            {
                const int n=8;
                for(int j=0;j<=9;j++)
                {
                    float t=j/9f;
                    Vector3 p=Vector3.Lerp(a,control,t), q=Vector3.Lerp(control,b,t);
                    Vector3 center=Vector3.Lerp(p,q,t);
                    Vector3 axis=(q-p).normalized;
                    Vector3 w=Vector3.Cross(axis,Vector3.forward).normalized;
                    if(w.sqrMagnitude<.5f) w=Vector3.right;
                    Vector3 d=Vector3.Cross(w,axis);
                    float scale=Mathf.Lerp(.88f,end,t*t)+.13f*Mathf.Sin(t*Mathf.PI);
                    int first=vertices.Count;
                    for(int i=0;i<n;i++)
                    {
                        float angle=i*Mathf.PI*2/n;
                        Vertex(center+scale*(w*(breadth*Mathf.Cos(angle))+d*(depth*Mathf.Sin(angle))),color);
                        if(j==0)continue;
                        int k=first+i, h=first+(i+1)%n;
                        Quad(k-n,k,h,h-n);
                    }
                }
            }

            void Cowl()
            {
                Bead(edge,0,1.563f,-.062f,.242f,.279f,.224f,0,16);
                foreach(int s in Sides)
                {
                    Sweep(edge,V(.174f*s,1.518f,.067f),V(.204f*s,1.335f,.142f),
                        V(.068f*s,1.245f,.116f),.069f,.076f,.68f);
                    Sweep(clothColor,V(.158f*s,1.717f,.073f),V(.253f*s,1.575f,.058f),
                        V(.168f*s,1.269f,.079f),.064f,.111f,.84f);
                    Sweep(clothColor,V(-.025f*s,1.772f,.109f),V(.15f*s,1.774f,.122f),
                        V(.212f*s,1.501f,.093f),.087f,.114f,.37f);
                    Sweep(trim,V(0,1.721f,.218f),V(.215f*s,1.653f,.208f),V(.156f*s,1.324f,.156f),.008f,.007f,.6f);
                    if(id=="vesper")
                    {
                        Sweep(stone,V(0,1.756f,.208f),V(.254f*s,1.643f,.199f),V(.196f*s,1.349f,.16f),.005f,.005f);
                        Gem(Gold,s*.181f,1.446f,.179f,.014f);
                    }
                }
                if(id=="vesper") Gem(stone,0,1.721f,.231f,.025f);
            }

            void Hair()
            {
                if(id=="silens") return;
                int low = Tint(hair,.68f), bright = Tint(hair,1.16f);
                bool cropped = id is "van" or "chronus";
                bool covered = hood || id is "sorel" or "king" or "miner" or "cook" or "farm"
                    or "guide" or "alch" or "fish" or "press" or "crier";
                Bead(low,0,1.564f,-.087f,.181f,.173f,.131f,0,16);
                if (longHair)
                {
                    Bead(low,0,1.381f,-.151f,.196f,.273f,.085f,0,12);
                    for(int i=-7;i<=7;i++)
                        Sweep(i%3==0?low:hair,V(i*.021f,1.598f,-.126f),V(i*.03f,1.281f,-.237f),
                            V(i*.027f+(id=="ayl"?.117f:.029f),.908f+.006f*i*i,-.197f),.039f,.04f);
                    if (id is "sera" or "mara" or "lyra" or "tess" or "alch")
                        foreach(int s in Sides)
                            for(int i=0;i<4;i++)
                                Sweep(i==1?bright:i==2?low:hair,V((.145f+.011f*i)*s,1.6f,.074f),
                                    V((.22f-.015f*i)*s,1.349f,.152f),
                                    V((.116f+.017f*i)*s,1.041f+.058f*i,.122f+.006f*i),.024f,.023f);
                }
                if (covered)
                {
                    // Fringes emerge below the hat band. Keep top locks within the crown.
                    for(int i=-3;i<=3;i++)
                    {
                        float x=i*.04f,z=.155f-.005f*i*i;
                        Sweep(i%2==0?hair:low,V(x-.016f,1.628f,z-.027f),
                            V(x-.003f,1.594f,z+.022f),V(x+.045f,1.58f-.006f*i,z-.002f*i),
                            .022f,.017f);
                    }
                }
                else if(!cropped)
                {
                    Bead(hair,0,1.662f,-.012f,.187f,.114f,.175f,0,20);
                    bool fringe=id is "tess" or "cain" or "bol" or "vela" or "clerk" or "iss";
                    bool spiky=id is "pip" or "kleen" or "ayl";
                    for(int i=-5;i<=5;i++)
                    {
                        int strand=i%4==0?Tint(hair,.88f):hair;
                        float x=i*.026f,Sign=i< -2?-1:1;
                        float endY=fringe?1.568f+.006f*i:1.617f-.002f*i*i;
                        if(id=="kleen" && Mathf.Abs(i)<3) endY=1.653f;
                        var root=V(x*.68f-.036f,1.728f-.001f*i*i,-.021f);
                        var bend=V(x-.079f,1.816f-.004f*i*i,.21f-.002f*i*i);
                        var tip=V(x+Sign*.046f,endY+.011f*Mathf.Sin(i*1.25f),.181f-.003f*i*i);
                        Sweep(strand,root,bend,tip,.044f,.043f);
                        Sweep(bright,root+V(.005f,.014f,.014f),bend+V(.003f,.036f,.047f),
                            tip,.0036f,.004f);
                        if(spiky && i%2!=0)
                            Sweep(strand,V(x,1.661f,.031f),V(x*.88f+.004f,1.831f-.002f*i*i,.097f),
                                V(x*1.2f+.073f,1.825f-.003f*i*i,-.108f),.049f,.059f);
                    }
                }
                foreach(int s in Sides)
                {
                    Bead(hair,s*.153f,1.587f,-.021f,.048f,.105f,.107f,-s*12);
                    if (id is "mara" or "bor")
                        for(int i=0;i<6;i++)
                            Bead(i%2==0?hair:low,s*(.16f+.022f*Mathf.Sin(i)),1.642f-i*.043f,-.066f,.075f,.069f,.087f);
                    if(id=="vela" || id=="fish" || (id=="carp" && s<0))
                    {
                        for(int i=0;i<9;i++)
                        {
                            float y=1.611f-i*.041f;
                            float turn=(i%2==0?1:-1)*s;
                            Sweep(i%2==0?hair:Tint(hair,.88f),V(.161f*s-.02f*turn,y,.061f+.007f*i),
                                V(.163f*s+.042f*turn,y-.028f,.098f+.007f*i),
                                V(.164f*s-.006f*turn,y-.089f,.069f+.007f*i),.031f,.031f,.43f);
                        }
                        Rod(trim,V(.164f*s,1.208f,.131f),V(.164f*s,1.241f,.131f),.026f);
                        Sweep(hair,V(.164f*s,1.217f,.131f),V(.177f*s,1.165f,.168f),V(.148f*s,1.099f,.131f),.03f,.026f);
                    }
                    else if (longHair || beard || covered)
                        Sweep(hair,V(s*.143f,1.639f,.075f),V(.178f*s,1.512f,.087f),
                            V(.158f*s,longHair?1.262f:1.408f,.121f),.033f,.039f);
                }
                if (beard) Beard(low,bright);
            }

            void Beard(int low, int bright)
            {
                float end = id switch {
                    "bor" => 1.043f, "sera" => 1.131f, "king" => 1.257f, "wood" => 1.261f,
                    "chronus" => 1.082f, _ => 1.205f
                };
                bool plait = id=="bor" || id=="chronus";
                Bead(low,0,1.345f,.075f,.141f,.087f,.092f);
                for(int i=-3;i<=3;i++)
                {
                    int c = i%2==0 ? hair : Tint(hair,.865f);
                    float h=1.373f+.011f*Mathf.Abs(i), z=.133f-.008f*i*i;
                    Sweep(c,V(.041f*i,h,z),V(.049f*i+.021f,1.338f,.218f-.008f*i*i),
                        V(.024f*i-.023f,end+.012f*i*i,.21f-.006f*i*i),.041f,.038f);
                }
                foreach(int s in Sides)
                {
                    Sweep(hair,V(.144f*s,1.455f,.035f),V(.155f*s,1.328f,.093f),V(.089f*s,end+.074f,.17f),.034f,.042f);
                    Sweep(hair,V(.005f*s,1.444f,.16f),V(.067f*s,1.452f,.165f),
                        V(.111f*s,1.381f,.115f),.014f,.021f);
                    Sweep(bright,V(.008f*s,1.442f,.178f),V(.064f*s,1.456f,.187f),
                        V(.109f*s,1.388f,.116f),.004f,.004f);
                    if(!plait)continue;
                    for(int i=0;i<6;i++)
                        Bead(i%2==0?bright:hair,.097f*s,1.365f-i*.041f,.15f+i*.008f,
                            .029f,.038f,.034f,i%2==0?32:-32);
                    Rod(Brass,V(.097f*s,1.141f,.193f),V(.097f*s,1.177f,.193f),.035f);
                    Gem(stone,.097f*s,1.16f,.226f,.014f);
                }
            }
        }
    }
}
