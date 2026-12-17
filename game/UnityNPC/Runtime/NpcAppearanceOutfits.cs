using UnityEngine;

namespace Dreamspace.Npcs
{
    public sealed partial class NpcAppearance
    {
        partial class Tailor
        {
            const int Mahogany = 0x48292a, DarkSteel = 0x2c3c50, Linen = 0xdfcfb2;
            bool Vocation => id is "miner" or "wood" or "farm" or "fish" or "carp" or "press" or "cook" or "clerk" or "crier" or "guide" or "alch";
            bool Apron => id is "mara" or "pip" or "bor" or "carp" or "cook" or "farm";
            bool Court => id is "king" or "vela" or "cain" or "sorel";
            bool Slender => id is "tess" or "mara" or "vela" or "lyra" or "ayl" or "alch" or "press" or "fish";
            bool Strong => id is "wood" or "bor" or "miner" or "king" or "cook" || armor;
            float Waist => Slender?.132f:Strong?.169f:.147f;
            float Shoulder => Slender?.159f:Strong?.198f:.176f;

            // A fitted strip follows the body from the low edge up. The reverse side
            // has its own normals, so the lining can be seen inside the cape.
            void Fabric(int dye,int lining,Vector3[] left,Vector3[] right)
            {
                for(int side=0;side<2;side++)
                {
                    for(int i=0;i<left.Length;i++)
                    {
                        int p=Vertex(side==0?left[i]:right[i],side==0?dye:lining);
                        Vertex(side==0?right[i]:left[i],side==0?dye:lining);
                        if(i>0) Quad(p-2,p-1,p+1,p);
                    }
                }
            }

            void Seam(int color,Vector3[] path,float gauge)
            {
                for(int i=1;i<path.Length;i++) Rod(color,path[i-1],path[i],gauge,gauge,6);
            }

            void Inlay(int s,Vector3 p,float scale,int bright,int dark)
            {
                Vector3 P(float x,float y) => p + V(x*s,y,.002f)*scale;
                Sweep(bright,P(.0f,0),P(.025f,.031f),P(.004f,.083f),.004f*scale,.003f*scale);
                Sweep(dark,P(.0f,0),P(-.033f,.038f),P(.004f,.083f),.007f*scale,.003f*scale);
                Sweep(bright,P(.008f,.013f),P(.047f,.033f),P(.039f,.059f),.004f*scale,.003f*scale);
                Gem(bright,p.x,p.y+.036f*scale,p.z+.003f,.006f*scale);
            }

            void Outfit()
            {
                joint=Joint.Feet;
                foreach (int s in Sides) Leg(s);
                Hem();
                joint=Joint.Chest;
                float w=Waist, a=Shoulder;
                int jacket=armor?DarkSteel:clothColor;
                Rings(jacket,Vector3.zero,Quaternion.identity,24,
                    V(w+.029f,.853f,.131f),V(w+.014f,.933f,.125f),
                    V(w,1.033f,.11f),V(a*.94f,1.221f,.131f),
                    V(a,1.33f,.129f),V(a,1.389f,.096f),V(.079f,1.435f,.064f));
                float neck=Strong?.067f:Slender?.055f:.06f;
                Rings(skin,V(0,0,-.012f),Quaternion.identity,24,
                    V(.126f,1.381f,.094f),V(neck+.012f,1.435f,.074f),
                    V(neck,1.48f,.062f),V(neck+.006f,1.545f,.07f));
                Band(ghost?edge:Mahogany,.919f,w+.023f,.139f,.083f,-.011f);
                foreach(float h in new[]{.925f,.992f})
                    Band(Tint(trim,.66f),h,w+(h<.95f?.024f:.015f),h<.95f?.139f:.132f,.007f);
                for(int i=-5;i<=5;i++)
                {
                    float angle=i*.244f;
                    Bead(trim,(w+.017f)*Mathf.Sin(angle),.961f,.135f*Mathf.Cos(angle),.005f,.005f,.007f);
                }
                Gem(trim,0,.958f,.143f,.037f);
                Gem(edge,0,.958f,.151f,.03f);
                Gem(stone,0,.958f,.161f,.018f);
                if(!ghost && !Vocation && id!="lyra") Cape();
                if(Apron) Bib();
                else if(armor) Plate();
                else Doublet();
                Collar();
                if (id is "pip" or "bol" or "van" or "cain" or "sorel" or "clerk" or "press")
                    Book(-.135f,.878f,.135f);
                if(id=="ayl") Quiver();
                if(id=="dusk" || id=="kleen" || id=="bol") Dagger();
                if(id=="tess" || id=="vesper")
                {
                    Bead(Leather,-.15f,.875f,.125f,.062f,.084f,.054f);
                    Disc(Brass,V(-.15f,.898f,.178f),.032f);
                    Gem(stone,-.15f,.898f,.192f,.015f);
                }
                TradeDress();
                foreach(int s in Sides) Arm(s);
            }

            void Leg(int s)
            {
                var hip=V(.092f*s,.875f,0);
                var knee=id=="iss" ? V(.111f*s,.786f,.344f) : V(.115f*s,.493f,.024f*s);
                var ankle=id=="iss" ? V(.114f*s,.368f,.367f) : V(.125f*s,.104f,.042f*s-.021f);
                int pants=ghost?edge:id=="farm"?0x595137:Ink;
                int boot=ghost?clothColor:armor||hood?DarkSteel:Mahogany;
                Vector3 delta=knee-ankle;
                Quaternion up=Quaternion.FromToRotation(Vector3.up,delta);
                Rod(pants,hip,knee,.099f,.064f,14);
                Rod(pants,knee,ankle,.06f,.044f,14);
                float cuff = armor?.36f:id=="fish"?.392f:.28f;
                Rings(boot,ankle,up,16,V(.052f,-.035f,.069f),V(.048f,.042f,.059f),
                    V(.058f,.137f,.07f),V(.072f,cuff*.82f,.073f),V(.066f,cuff,.071f));
                for(int k=0;k<2;k++)
                {
                    float h=k==0?.043f:cuff-.032f, r=k==0?.059f:.078f;
                    Vector3 p=ankle+delta.normalized*h;
                    Rod(ghost?trim:armor?Steel:Leather,p,p+delta.normalized*.032f,r,r+.003f,16);
                    Rod(trim,p,p+delta.normalized*.005f,r+.003f,r+.004f,16);
                    Bead(trim,p.x+.04f*s,p.y+.017f,p.z+r*.84f,.008f,.008f,.007f);
                }
                // A rising instep and separate toe, welt and sole.
                Vector3 foot=ankle-V(0,.104f,0);
                var facing=Quaternion.Euler(0,s*7f,0);
                Rings(pants,foot+V(0,0,.052f),facing,16,V(.06f,0,.137f),V(.065f,.024f,.14f));
                Rings(boot,foot+V(0,0,.052f),facing,16,V(.063f,.023f,.138f),V(.059f,.062f,.13f),
                    V(.052f,.083f,.098f),V(.045f,.096f,.049f));
                Bead(boot,foot.x,foot.y+.087f,foot.z+.013f,.058f,.055f,.086f);
                if(armor)
                {
                    Bead(Steel,knee.x,knee.y,knee.z+.046f,.074f,.097f,.043f);
                    Gem(Silver,knee.x,knee.y,knee.z+.083f,.054f);
                    Gem(DarkSteel,knee.x,knee.y,knee.z+.102f,.031f);
                    Gem(stone,knee.x,knee.y,knee.z+.119f,.012f);
                    Sweep(Silver,ankle+V(0,.341f,.067f),ankle+V(0,.211f,.098f),
                        ankle+V(0,.063f,.062f),.062f,.016f,.23f);
                    Inlay(s,ankle+V(0,.212f,.104f),1f,Gold,Steel);
                    Rings(Steel,foot+V(.011f*s,0,.116f),facing,16,V(.063f,.022f,.084f),
                        V(.06f,.054f,.08f),V(.052f,.076f,.063f),V(.036f,.085f,.028f));
                    Sweep(Silver,foot+V(.058f,.031f,.094f),foot+V(.007f,.149f,.092f),
                        foot+V(-.058f,.031f,.094f),.006f,.007f,.72f);
                }
                if(ghost)
                    for(int i=0;i<5;i++) Gem(i%2==0?trim:stone,
                        s*(.215f+.063f*Mathf.Sin(i*2f)),.09f+i*.133f,.19f*Mathf.Cos(i*1.2f),.009f+i*.001f);
            }

            void Hem()
            {
                if(id=="iss")
                {
                    Bead(edge,0,.835f,-.035f,.182f,.108f,.152f);
                    return;
                }
                float h=id switch {
                    "fish" or "mara" or "press" or "cook" => .345f,
                    "dusk" or "guide" or "cain" or "ayl" => .576f, "lyra" => .041f,
                    _ => skirt?.087f:.692f
                };
                float width=skirt ? (id=="lyra"?.345f:.285f) : .214f;
                float depth=skirt ? .226f:.162f;
                int count=skirt?32:24;
                float turn=2f*Mathf.PI/count;
                Vector3[] Line(int i)
                {
                    float a=i*turn, x=Mathf.Sin(a),z=Mathf.Cos(a);
                    float pleat=i%2==0?.013f:-.009f;
                    float wave=skirt?.061f*Mathf.Cos(3*a):.043f*Mathf.Sin(a*4);
                    float hem=h+Mathf.Abs(wave)+(armor?.052f*Mathf.Abs(x):0);
                    return new[]{
                        V(x*(width+pleat),hem,z*(depth+pleat)),
                        V(x*(width+pleat-.004f),hem+.027f,z*(depth+pleat-.004f)),
                        V(x*(width+pleat-.009f),hem+.064f,z*(depth+pleat-.009f)),
                        V(x*(.188f+pleat*.24f),.847f,z*.151f),
                        V(x*(Waist+.016f),.95f,z*.134f)
                    };
                }
                for(int i=0;i<count;i++)
                {
                    var l=Line(i); var r=Line(i+1);
                    int dye=i%2==0?clothColor:Tint(clothColor,.88f);
                    if(armor) dye=i%2==0?DarkSteel:Steel;
                    Fabric(dye,edge,l,r);
                    Rod(trim,l[1],r[1],.005f);
                    Rod(edge,l[2],r[2],.006f);
                    if (i%4==0)
                    {
                        Seam(armor?Silver:Tint(dye,1.29f),l,.0045f);
                        Gem(trim,l[2].x,l[2].y,l[2].z,.012f);
                    }
                }

                if(skirt && !Apron || armor || Court)
                {
                    float low=skirt?h+.072f:.54f;
                    foreach(int s in Sides)
                    {
                        float offset=skirt?.239f:.188f;
                        var outer=new[]{V(0,low,offset),V(.078f*s,low+.087f,offset),V(.084f*s,.872f,.157f),V(.064f*s,.93f,.136f)};
                        var middle=new[]{V(0,low+.001f,offset),V(0,low+.087f,offset+.017f),V(0,.872f,.17f),V(0,.93f,.14f)};
                        Fabric(edge,clothColor,middle,outer);
                        Seam(trim,outer,.005f);
                        Sweep(trim,middle[1],V(.078f*s,low+.13f,offset+.015f),
                            V(.022f*s,low+.216f,offset-.004f),.005f,.004f);
                    }
                    Gem(stone,0,low+.086f,(skirt?.259f:.21f),.019f);
                }
            }

            void Cape()
            {
                int mantle=id=="bol"?0x244d95:edge;
                float hem=skirt?.102f:id is "king" or "cain"?.243f:.48f;
                Vector3[] Column(int i)
                {
                    float x=i/8f, fold=i%2==0?.022f:-.022f;
                    return new[]{V(x*.336f,hem+.14f*x*x,-.264f+fold),
                        V(x*.31f,.66f,-.21f+fold),V(x*.261f,1.195f,-.162f+fold*.6f),
                        V(x*.196f,1.373f,-.105f)};
                }
                for(int i=-8;i<8;i++)
                {
                    var l=Column(i); var r=Column(i+1);
                    Fabric(Tint(mantle,1.36f),mantle,l,r);
                    Rod(trim,l[0],r[0],.007f);
                    if(i==-8||i==7) Seam(trim,i==-8?l:r,.009f);
                }
                foreach(int s in Sides)
                    Sweep(trim,V(0,1.094f,-.203f),V(.17f*s,1.175f,-.207f),
                        V(.154f*s,1.32f,-.155f),.006f,.006f);
                Gem(stone,0,1.16f,-.199f,.039f);
            }

            void Bib()
            {
                int dye=id switch { "bor" or "carp" => 0x673d30, "pip" => Linen, "farm" => 0x385460, _ => Parchment };
                float hem=id=="cook" || id=="mara"?.445f:.566f;
                float drop=skirt?.248f:.205f;
                Vector3[] Edge(float t) => new[]{V(.131f*t,hem,drop-.025f*t*t),
                    V(.142f*t,hem+.05f,drop-.03f*t*t),V(.134f*t,.81f,.181f-.026f*t*t),
                    V(.103f*t,.919f,.15f-.019f*t*t)};
                for(int i=-4;i<4;i++)
                {
                    var l=Edge(i*.25f); var r=Edge((i+1)*.25f);
                    Fabric(dye,edge,l,r);
                    Rod(edge,l[1],r[1],.006f);
                }
                foreach(int s in Sides)
                {
                    Seam(edge,Edge(s),.006f);
                    var strap=new[]{V(.092f*s,.991f,.108f),V(.103f*s,1.24f,.122f),
                        V(.132f*s,1.367f,.088f),V(.131f*s,1.415f,-.016f),V(.11f*s,1.287f,-.119f)};
                    Seam(dye,strap,.018f);
                    Disc(Brass,V(.103f*s,1.248f,.145f),.013f);
                    Inlay(s,V(.082f*s,hem+.079f,drop-.011f),.87f,edge,trim);
                }
                Vector3[] BibEdge(float t) => new[]{V(.105f*t,.988f,.135f-.021f*t*t),
                    V(.124f*t,1.154f,.153f-.025f*t*t), V(.117f*t,1.255f+.014f*t*t,.153f-.026f*t*t)};
                for(int i=-4;i<4;i++)
                {
                    var left=BibEdge(i*.25f); var right=BibEdge((i+1)*.25f);
                    Fabric(dye,edge,left,right);
                    Rod(edge,left[2],right[2],.005f);
                    Rod(trim,left[2]-V(0,.011f,0),right[2]-V(0,.011f,0),.0024f);
                }
                if(id!="cook")
                    foreach(int s in Sides) Inlay(s,V(s*.052f,1.049f,.153f),1.16f,edge,trim);
                if(id=="mara") Flask(-.144f,.913f,.137f);
            }

            void Plate()
            {
                int plate=id=="kleen"?0x394b65:0x90adc7;
                for(int k=0;k<4;k++)
                {
                    float y=1.013f+.058f*k, z=.127f+k*.01f;
                    foreach(int s in Sides)
                    {
                        Vector3 l=V(0,y,z), m=V(.11f*s,y+.026f,z+.004f), r=V(.184f*s,y+.089f,.062f);
                        Sweep(plate,l,m,r,.044f,.027f,.6f);
                        Sweep(Silver,l+V(0,-.011f,.025f),m+V(0,-.014f,.026f),r,.006f,.007f,.47f);
                    }
                }
                foreach(int s in Sides)
                {
                    Bead(plate,s*.093f,1.288f,.105f,.115f,.102f,.062f,-s*22,18);
                    Sweep(Silver,V(0,1.236f,.176f),V(.145f*s,1.251f,.219f),V(.218f*s,1.377f,0),.012f,.013f);
                    Sweep(trim,V(0,1.276f,.178f),V(.156f*s,1.303f,.192f),V(.15f*s,1.396f,.069f),.007f,.008f);
                    Inlay(s,V(.079f*s,1.27f,.171f),.88f,DarkSteel,Silver);
                    Inlay(s,V(.063f*s,1.056f,.179f),.81f,Gold,Silver);
                }
                Gem(Silver,0,1.281f,.174f,.054f);
                Gem(DarkSteel,0,1.281f,.191f,.042f);
                Gem(stone,0,1.281f,.207f,.027f);
                Scarf();
            }

            void Collar()
            {
                bool shawl=hood||armor||id is "ayl" or "guide" or "crier";
                bool folded=Apron||id is "clerk" or "press" or "wood";
                int facing=folded?Linen:shawl?clothColor:edge;
                float top=hood?1.501f:shawl?1.483f:folded?1.453f:1.47f;
                float w=shawl?.103f:Strong?.09f:.081f;
                Rings(facing,Vector3.zero,Quaternion.identity,28,
                    V(.144f,1.386f,.111f),V(w+.01f,1.431f,.093f),V(w,top,.086f));
                Band(folded?edge:trim,top-.008f,w+.002f,.087f,.006f);
                foreach(int s in Sides)
                {
                    if(folded)
                    {
                        var left=new[]{V(.059f*s,1.33f,.132f),V(0,1.399f,.124f),V(0,top,.087f)};
                        var right=new[]{left[0],V(.104f*s,1.39f,.096f),V(.079f*s,top-.003f,.035f)};
                        Fabric(Parchment,Linen,left,right);
                        Seam(edge,left,.003f);
                    }
                    else
                    {
                        Sweep(shawl?edge:clothColor,V(w*s,top-.013f,.037f),V(.068f*s,1.405f,.14f),
                            V(-.037f*s,1.371f,.127f),.022f,.014f,.69f);
                    }
                }
                if(!shawl)
                {
                    Disc(trim,V(0,1.383f,.133f),.017f);
                    Gem(stone,0,1.383f,.145f,.011f);
                }
            }

            void Scarf()
            {
                Band(clothColor,1.365f,.153f,.138f,.082f,-.048f);
                Band(edge,1.411f,.118f,.114f,.041f,-.015f);
                foreach(int s in Sides)
                    Sweep(clothColor,V(.125f*s,1.422f,.044f),V(.06f*s,1.327f,.169f),
                        V(-.096f*s,1.414f,.117f),.028f,.027f);
                Sweep(clothColor,V(.092f,1.395f,.094f),V(.254f,1.385f,-.134f),
                    V(.32f,1.056f,-.238f),.067f,.039f,.37f);
            }

            void Doublet()
            {
                int lining=Court || id is "sera" or "clerk" or "press"?Parchment:edge;
                foreach(int s in Sides)
                {
                    var l=new[]{V(0,1.048f,.122f),V(.053f*s,1.237f,.147f),
                        V(.102f*s,1.356f,.109f),V(.074f*s,1.44f,.051f)};
                    var r=new[]{V(.022f*s,1.074f,.122f),V(.121f*s,1.247f,.117f),
                        V(Shoulder*s,1.359f,.056f),V(.103f*s,1.43f,.018f)};
                    Fabric(lining,edge,l,r);
                    Seam(trim,l,.0055f); Seam(Tint(trim,.69f),r,.007f);
                    if (Court || id is "sera" or "chronus" or "vesper")
                    {
                        for(int i=0;i<3;i++)
                        {
                            float y=1.005f+i*.038f;
                            Sweep(trim,V(.01f*s,y,.131f),V(.122f*s,y+.011f,.147f),V(.139f*s,y+.047f,.063f),.004f,.005f);
                            Bead(trim,.088f*s,y+.012f,.127f,.008f,.008f,.006f);
                        }
                        Inlay(s,V(.082f*s,1.216f,.144f),1.08f,edge,Gold);
                    }
                }
                Band(edge,1.379f,.121f,.105f,.064f,-.024f);
                Band(trim,1.434f,.099f,.091f,.006f);
                if (!Vocation || id=="alch")
                {
                    Gem(trim,0,1.264f,.147f,.038f);
                    Gem(stone,0,1.264f,.165f,.024f);
                }
                if(id is "king" or "sera" or "vela" or "van" or "lyra" or "chronus" or "vesper")
                {
                    int satin=id=="king"?Linen:edge;
                    foreach(int s in Sides)
                    {
                        Sweep(satin,V(.053f*s,1.394f,.073f),V(.227f*s,1.42f,.055f),
                            V(.264f*s,1.253f,-.038f),.072f,.084f,.4f);
                        Sweep(trim,V(.034f*s,1.297f,.168f),V(.17f*s,1.407f,.148f),
                            V(.254f*s,1.325f,.032f),.009f,.011f,.6f);
                        for(int k=0;k<7;k++)
                        {
                            float t=k/6f;
                            Bead(trim,(.029f+.122f*t)*s,1.285f+.053f*t*t,.161f-.061f*t*t,.007f,.007f,.007f);
                        }
                        Disc(trim,V(.166f*s,1.353f,.108f),.026f);
                        Gem(stone,.166f*s,1.353f,.118f,.016f);
                    }
                }
                if (hood || id is "ayl" or "guide" or "crier") Scarf();
                if (id is "dusk" or "ayl" or "guide" or "press" or "crier" or "fish")
                {
                    var loop=new[]{V(-.13f,1.001f,.103f),V(.026f,1.191f,.146f),V(.175f,1.367f,.111f)};
                    Seam(Leather,loop,.023f);
                    Disc(Brass,V(.096f,1.259f,.163f),.026f);
                    Gem(stone,.096f,1.259f,.173f,.014f);
                }
            }

            void Arm(int s)
            {
                joint = s>0?Joint.Left:Joint.Right;
                bool metal=id=="bor" && s<0;
                bool points=id=="less" && s>0;
                bool staff=s<0 && id is "sera" or "van" or "sorel";
                bool carrying=s<0 && (Vocation || id is "chronus" or "vesper" or "silens");
                bool lifted=staff || carrying || metal || (s<0 && id is "pip" or "mara" or "tess");
                bool hip=s>0 && id is "ayl" or "tess" or "miner" or "king" or "press" or "carp";
                var a=V(Shoulder*s,1.361f,0);
                var b=V((Shoulder+.062f)*s,1.065f,-.038f);
                var c=V((Shoulder+.064f)*s,.813f,.071f);
                if(lifted)
                {
                    b=V(-(Shoulder+.044f),1.068f,.024f);
                    c=V(metal?-.326f:-.305f,1.099f,.25f);
                    if(id is "chronus" or "vesper" or "silens") c=V(-.319f,1.113f,.258f);
                }
                if(points)c=V(.184f,.949f,.207f);
                if(hip)
                {
                    b=V(.346f,1.146f,-.027f);
                    c=V(.221f,.977f,.108f);
                }
                if(id=="iss")
                {
                    b=V(.202f*s,1.05f,.112f);
                    c=V(.128f*s,.861f,.301f);
                }
                var hand=metal?Steel:id is "dusk" or "miner" or "wood" or "vesper"?Mahogany:skin;
                var sleeve=armor || metal ? DarkSteel : id is "pip" or "mara" or "cook" or "clerk" or "carp" ? Parchment : clothColor;
                var lining=armor?Silver:metal?Brass:trim;
                Vector3 v=(b-a).normalized, w=(c-b).normalized;
                float shoulder=Strong?.089f:Slender?.069f:.076f;
                Bead(sleeve,a.x,a.y,a.z,shoulder,shoulder*.86f,shoulder,0,16);
                Rod(sleeve,a,b,shoulder,.052f,16);
                if(Apron||id=="crier")
                    Bead(sleeve,a.x+v.x*.086f,a.y+v.y*.086f,0,shoulder*1.12f,.122f,shoulder*1.1f,s*8,14);
                Rod(lining,b-v*.047f,b-v*.015f,.063f,.061f,14);
                Rod(edge,b-v*.042f,b-v*.032f,.065f,.063f,14);
                Bead(sleeve,b.x,b.y,b.z,.055f,.058f,.055f,0,14);
                bool robe = skirt && !Vocation;
                bool cuffed = lifted || points || hip;
                float forearm=(c-b).magnitude;
                float bell=cuffed?.054f:.083f;
                Rings(robe?sleeve:hand,b,Quaternion.FromToRotation(Vector3.up,w),14,
                    V(.052f,0,.052f),V(.057f,.074f,.055f),
                    V(robe?bell-.007f:.037f,forearm-.036f,robe?bell-.007f:.034f),
                    V(robe?bell:.033f,forearm,robe?bell:.032f));
                if(metal || armor || id is "dusk" or "ayl" or "wood" or "miner" or "carp" or "guide")
                {
                    Rod(metal||armor?Steel:Leather,b+w*.038f,c,.068f,.042f,14);
                    Rod(lining,b+w*.032f,b+w*.05f,.073f,.073f,14);
                    Rod(lining,c-w*.022f,c,.05f,.051f,14);
                }
                if(robe)
                {
                    Rod(lining,c-w*.032f,c,bell-.003f,bell+.006f,16);
                    Rod(edge,c-w*.024f,c-w*.008f,bell,bell+.006f,16);
                    Rod(edge,c,c+w*.003f,bell+.001f,bell,16);
                    Rod(hand,c,c+w*.037f,.033f,.031f,14);
                }
                if (metal)
                {
                    // Copper hinge, nested rune cylinders, a branching channel and sapphire core.
                    Vector3 front=Vector3.ProjectOnPlane(Vector3.forward,v).normalized;
                    Disc(Brass,b+front*.056f,.064f);
                    Disc(DarkSteel,b+front*.071f,.047f);
                    Gem(stone,b.x,b.y,b.z+.084f,.028f);
                    Vector3 basePoint=b;
                    for(int k=0;k<4;k++)
                    {
                        float u=.042f+k*.052f;
                        Rod(k%2==0?Steel:DarkSteel,basePoint-v*u,basePoint-v*(u+.044f),.078f,.081f,14);
                        Rod(Brass,basePoint-v*u,basePoint-v*(u+.009f),.084f,.085f,14);
                        Vector3 p=b-v*(u+.02f)+front*.082f;
                        Rod(stone,p-V(0,.03f,0),p+V(0,.03f,0),.006f);
                        foreach(int side in Sides)
                            Rod(stone,p,p+V(side*.026f,.022f,0),.004f);
                    }
                    for(int k=0;k<3;k++)
                    {
                        Vector3 p=b+w*(.064f+.057f*k);
                        Rod(Brass,p,p+w*.012f,.071f-k*.006f,.069f-k*.006f);
                        Gem(stone,p.x-.062f+k*.007f,p.y,p.z,.017f);
                    }
                }
                if (armor || metal || id=="miner")
                {
                    int baseColor=metal?Brass:id=="bol"?Silver:Steel;
                    for(int i=0;i<3;i++)
                    {
                        var cap=a+v*(.097f-.048f*i)+V(s*.008f,0,0);
                        Rod(baseColor,cap-v*.062f,cap,.082f,.104f,18);
                        Rod(metal?Gold:DarkSteel,cap-v*.013f,cap,.105f,.109f,18);
                        Rod(Silver,cap-v*.005f,cap,.108f,.109f,18);
                    }
                    Bead(baseColor,a.x,a.y+.023f,0,.103f,.079f,.102f,0,16);
                    Inlay(s,V(a.x+s*.024f,a.y-.055f,.115f),.94f,Gold,DarkSteel);
                    Gem(stone,a.x+s*.024f,a.y-.082f,.112f,.014f);
                    if(armor)
                    {
                        Sweep(baseColor,a+V(.05f*s,-.04f,0),a+V(.123f*s,.021f,0),
                            a+V(.124f*s,.129f,0),.038f,.073f);
                        Sweep(Gold,a+V(.073f*s,-.051f,.068f),a+V(.138f*s,.029f,.075f),
                            a+V(.124f*s,.127f,0),.005f,.007f);
                    }
                }
                Vector3 palm=c+w*.046f;
                Hand(s,hand,palm,w,lifted,points);
                if(staff) Staff(palm);
                else if(metal) Hammer(palm);
                else if(carrying) TradeTool(palm);
                else if(lifted) Flask(palm.x,palm.y+.046f,palm.z+.019f);
            }

            void Hand(int s,int tone,Vector3 p,Vector3 w,bool grips,bool points)
            {
                Vector3 across=grips?Vector3.up:Vector3.Cross(w,Vector3.forward).normalized;
                Vector3 curl=grips?Vector3.right:Vector3.Cross(across,w).normalized;
                if(grips)
                    Bead(tone,p.x-.017f,p.y,p.z-.008f,.033f,.047f,.04f,0,12);
                else
                    Rod(tone,p-w*.055f,p+w*.032f,.029f,.037f,12);
                for(int k=0;k<4;k++)
                {
                    float len=k==3?.058f:k==1?.082f:.075f;
                    bool extends=points && k==0;
                    Vector3 start=p+across*((k-1.5f)*.018f)+(grips?V(-.028f,0,.011f):w*.023f);
                    Vector3 mid=start+w*(extends?.063f:len*.46f)+curl*(grips?.012f:.003f);
                    Vector3 bend=mid+w*(extends?.028f:grips?.006f:len*.26f)+curl*(extends?0:grips?.029f:.013f);
                    Vector3 tip=bend+w*(extends?.019f:grips?-.024f:.007f)+curl*(extends?0:grips?.019f:.013f);
                    Rod(tone,start,mid,.0115f,.0103f,8);
                    Rod(tone,mid,bend,.0105f,.0095f,8);
                    Rod(tone,bend,tip,.0097f,.0076f,8);
                    Bead(tone,tip.x,tip.y,tip.z,.0078f,.008f,.008f);
                }
                var thumb=grips?p+V(.018f,.046f,.004f):p+V(-s*.046f,.004f,.008f);
                Rod(tone,p-w*.024f,thumb,.018f,.013f);
                Rod(tone,thumb,thumb+(grips?V(.015f,-.022f,.026f):w*.026f+curl*.023f),.013f,.01f);
                if(points)
                    for(int i=0;i<3;i++) Rod(shade,p+V(-.016f,.032f-i*.01f,.028f),p+V(.02f,.017f-i*.01f,.031f),.002f);
            }

            void Hammer(Vector3 p)
            {
                Vector3 h=p+V(0,.28f,0);
                Rod(Mahogany,p-V(0,.286f,0),h+V(0,.051f,0),.021f,.026f,14);
                for(int i=0;i<6;i++) Rod(Brass,p-V(0,.274f-i*.04f,0),p-V(0,.261f-i*.04f,0),.025f);
                Block(DarkSteel,h,.247f,.133f,.111f);
                foreach(int s in Sides)
                {
                    Block(Steel,h+V(s*.132f,0,0),.068f,.157f,.129f);
                    Block(Brass,h+V(s*.101f,0,0),.018f,.163f,.138f);
                    Block(Silver,h+V(s*.164f,0,0),.018f,.167f,.141f);
                    Inlay(s,h+V(s*.066f,-.037f,.058f),.74f,stone,Brass);
                }
                Disc(Brass,h+V(0,0,.063f),.053f);
                Gem(stone,h.x,h.y,h.z+.079f,.034f);
            }

            void Staff(Vector3 p)
            {
                float h=id=="van"?1.548f:1.735f;
                Rod(Mahogany,V(p.x,.069f,p.z),V(p.x,h,p.z),.017f,.014f,14);
                Rod(trim,V(p.x,.018f,p.z),V(p.x,.176f,p.z),.008f,.021f);
                Rod(trim,V(p.x,h-.19f,p.z),V(p.x,h,p.z),.014f,.033f);
                var hub=V(p.x,h+.067f,p.z);
                Hoop(trim,hub,.072f,.006f);
                foreach(int s in Sides)
                {
                    Sweep(trim,hub+V(0,-.117f,0),hub+V(s*.132f,-.036f,0),
                        hub+V(s*.088f,.119f,0),.012f,.014f);
                    if(id=="sera")
                        for(int i=0;i<3;i++)
                            Sweep(Silver,hub+V(s*.079f,.013f*i,0),hub+V(s*.116f,.014f*i,0),
                                hub+V(s*(.157f-i*.019f),.041f+.033f*i,0),.011f,.01f);
                }
                Gem(stone,hub.x,hub.y,hub.z,.032f);
                Gem(Pearl,hub.x,hub.y+.006f,hub.z+.021f,.008f);
            }

            void Flask(float x,float y,float z)
            {
                Rings(stone,V(x,y,z),Quaternion.identity,18,V(.029f,-.049f,.029f),
                    V(.046f,-.026f,.046f),V(.049f,.009f,.049f),V(.036f,.043f,.036f),
                    V(.021f,.054f,.021f),V(.023f,.079f,.023f));
                Rod(Brass,V(x,y+.058f,z),V(x,y+.076f,z),.027f);
                Rod(Leather,V(x,y+.076f,z),V(x,y+.094f,z),.018f,.02f);
                Rod(Gold,V(x,y-.027f,z),V(x,y-.021f,z),.047f,.048f,18);
                Bead(Pearl,x-.018f,y+.018f,z+.041f,.008f,.015f,.005f);
            }

            void Book(float x,float y,float z)
            {
                Block(Parchment,V(x,y,z),.142f,.189f,.061f);
                Block(Leather,V(x,y+.066f,z-.048f),.047f,.12f,.037f);
                Rod(Leather,V(x-.072f,y-.102f,z),V(x-.072f,y+.102f,z),.041f,-1f,14);
                foreach(int s in Sides)
                {
                    Block(edge,V(x,y,z+.037f*s),.154f,.205f,.013f);
                    Block(Brass,V(x+.065f,y+.089f*s,z+.044f),.028f,.027f,.005f);
                    Block(trim,V(x,y+.087f*s,z+.044f),.145f,.004f,.005f);
                    Block(trim,V(x+.059f*s,y,z+.044f),.004f,.171f,.005f);
                    Rod(Brass,V(x-.072f,y+.079f*s,z),V(x-.072f,y+.066f*s,z),.043f);
                }
                Block(Leather,V(x+.028f,y,z+.046f),.1f,.033f,.012f);
                Disc(Brass,V(x,y,z+.058f),.028f);
                Gem(stone,x,y,z+.069f,.015f);
            }

            void Dagger()
            {
                var a=V(.173f,.93f,.11f);
                var b=V(.239f,.469f,.055f);
                Rod(Leather,a,b,.043f,.011f,6);
                Rod(Brass,b,b+(a-b)*.103f,.009f,.019f);
                Rod(Silver,a,a+(b-a)*.082f,.046f,.041f);
                foreach(int s in Sides)
                    Sweep(Silver,a+V(0,.018f,0),a+V(.07f*s,.036f,0),
                        a+V(.092f*s,-.024f,0),.016f,.018f,.61f);
                Rod(Mahogany,a,a+V(0,.152f,0),.021f);
                for(int i=0;i<5;i++) Rod(Brass,a+V(0,.042f+i*.02f,0),a+V(0,.048f+i*.02f,0),.022f);
                Disc(Brass,a+V(0,.157f,0),.026f,.023f);
                Gem(stone,a.x,a.y+.157f,a.z+.026f,.018f);
            }

            void Quiver()
            {
                var lip=V(.278f,1.326f,-.205f);
                Rod(Leather,V(-.029f,.818f,-.245f),lip,.065f,.094f);
                for (int i=-1;i<=1;i++)
                {
                    var p = lip+V(.146f+i*.059f,.179f+i*.026f,0);
                    Rod(Brass,lip,p,.007f);
                    Rod(Pearl,p-V(.039f,.049f,0),p,.022f,.012f,4);
                }
            }
        }
    }
}
