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
                    _       => (0x41656c,0x492e24,0xd39566,0xe79369)
                };
                longHair = id is "sera" or "mara" or "tess" or "vela" or "lyra" or "ayl" or "cain";
                beard = id is "sera" or "king" or "bor" or "van" or "sorel";
                hood = id is "dusk" or "less";
                ghost = id is "less" or "iss";
                armor = id is "bol" or "kleen";
                skirt = longHair && id != "ayl" && id != "cain" || id is "sorel" or "van" or "less";
                trim = ghost ? Aqua : id == "sorel" ? 0xa43a46 : armor ? Silver : Gold;
                shade = Tint(skin,.74f);
                edge = Tint(clothColor,.61f);
            }

            static int Tint(int rgb,float f)
            {
                int Scale(int x) => Mathf.Min(255,(int)((x & 255)*f));
                return (Scale(rgb>>16)<<16) | (Scale(rgb>>8)<<8) | Scale(rgb);
            }

            void Face()
            {
                joint = Joint.Head;
                Rings(skin,Vector3.zero,Quaternion.identity,16,
                    V(.063f,1.365f,.102f),V(.125f,1.419f,.151f),
                    V(.176f,1.49f,.171f),V(.182f,1.618f,.174f),
                    V(.147f,1.69f,.141f),V(.07f,1.731f,.067f));
                int raven = ghost ? 0x193442 : Ink;
                int eye = id switch {
                    "kleen" or "vela" or "dusk" or "lyra" => stone,
                    "sera" or "bol" or "van" => 0x377098,
                    "mara" or "ayl" => 0x568052, _ => 0x744132
                };
                float expression = id switch {
                    "pip" or "bol" or "iss" => .015f,
                    "tess" or "mara" or "lyra" or "sera" => .009f,
                    "less" or "king" or "sorel" => -.006f, _ => .003f
                };
                int iris = ghost ? Aqua : eye;
                int brow = beard ? hair : Tint(hair,.7f);
                float stern = id switch {
                    "kleen" or "king" or "ayl" or "sorel" or "dusk" => .014f,
                    "iss" or "less" or "mara" => -.011f, _ => .003f
                };

                foreach(int s in Sides)
                {
                    Bead(skin,s*.168f,1.484f,.004f,.033f,.05f,.035f,-s*16);
                    Bead(shade,s*.183f,1.49f,.026f,.015f,.027f,.012f,-s*16);
                    if (id == "lyra")
                    {
                        for(int i=0;i<4;i++)
                            Rod(i%2==0?Aqua:hair,V(.169f*s,1.47f,.014f),
                                V((.265f-.009f*i)*s,1.548f-i*.031f,.01f),.024f,.002f);
                    }
                    if (id is "tess" or "lyra" or "vela" or "cain" or "ayl")
                    {
                        Rod(trim,V(.184f*s,1.46f,.048f),V(.204f*s,1.408f,.078f),.005f);
                        Gem(stone,.204f*s,1.399f,.078f,.017f);
                    }
                    if (id is "pip" or "mara")
                        for(int i=0;i<3;i++) Bead(shade,(.083f+.012f*i)*s,1.471f+i%2*.008f,.151f-i*.007f,.0045f,.004f,.004f);
                    if (id == "ayl" || id == "less")
                        for (int i=0;i<2;i++) Rod(id=="ayl"?Pearl:shade,V(.105f*s,1.466f-.013f*i,.136f),
                            V(.147f*s,1.474f-.015f*i,.088f),.006f,.002f);

                    float rise = id=="tess" && s>0 ? .013f : 0;
                    Rod(brow,V(.032f*s,1.556f-stern+rise,.17f),
                        V(.096f*s,1.559f+stern+rise,.15f),beard?.013f:.009f,.006f);
                    Rod(brow,V(.096f*s,1.559f+stern+rise,.15f),V(.128f*s,1.551f+rise,.123f),.007f,.002f);
                    joint = Joint.Eyes;
                    Bead(raven,s*.071f,1.51f,.151f,.041f,.035f,.025f,0,12);
                    Bead(ghost?0xbce9df:Pearl,s*.071f,1.504f,.154f,.036f,.032f,.025f,0,12);
                    Bead(iris,s*.069f,1.505f,.174f,.022f,.029f,.011f,0,10);
                    Bead(raven,s*.068f,1.508f,.18f,.012f,.023f,.009f);
                    Bead(Pearl,s*.068f-.006f,1.52f,.189f,.006f,.007f,.002f);
                    if(longHair) Rod(raven,V(s*.092f,1.527f,.162f),V(.121f*s,1.542f,.13f),.008f,.002f);
                    joint = Joint.Head;
                    if (id=="van") Lens(s*.073f,1.507f,.197f,.055f,false);
                    if (id=="pip") Lens(s*.078f,1.65f,.192f,.067f,true);
                    if (hood)
                        Rod(clothColor,V(.192f*s,1.335f,.09f),V(.195f*s,1.645f,.094f),.065f,.058f);
                }

                Bead(skin,0,1.469f,.165f,beard?.026f:.019f,.03f,.023f);
                Bead(shade,0,1.452f,.177f,.013f,.005f,.009f);
                joint = Joint.Mouth;
                Bead(ghost?0x305865:0x692f35,0,1.424f,.158f,.033f,.005f,.008f);
                foreach (int s in Sides)
                    Rod(ghost?0x305865:0x692f35,V(0,1.423f,.161f),V(s*.047f,1.424f+expression,.147f),.0055f,.003f);
                if (id=="pip") Bead(Pearl,0,1.428f,.164f,.031f,.006f,.004f);
                joint = Joint.Head;
                Hair();
                if (hood)
                {
                    Bead(clothColor,0,1.598f,-.077f,.24f,.244f,.194f);
                    foreach(int s in Sides)
                    {
                        Rod(clothColor,V(0,1.779f,.115f),V(.187f*s,1.624f,.117f),.085f,.075f);
                        Rod(trim,V(0,1.73f,.188f),V(.178f*s,1.586f,.163f),.007f);
                        Rod(trim,V(.178f*s,1.586f,.163f),V(.159f*s,1.349f,.15f),.007f);
                    }
                }

                if (id is "sera" or "king" or "bor" or "lyra" or "pip")
                {
                    Band(id=="pip"?Leather:trim,1.586f,.20f,.193f,.032f);
                    if (id != "pip") Gem(stone,0,1.599f,.198f,.027f);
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
                if (id=="van")
                {
                    Rod(Gold,V(-.022f,1.514f,.196f),V(.022f,1.514f,.196f),.004f);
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

            void Hair()
            {
                int low = Tint(hair,.68f), bright = Tint(hair,1.18f);
                Bead(low,0,1.563f,-.083f,.195f,.197f,.164f,0,12);
                if (longHair)
                {
                    Bead(hair,0,1.366f,-.151f,.212f,.297f,.095f,0,12);
                    for(int i=-3;i<=3;i++)
                        Rod(i%2==0?low:hair,V(i*.051f,1.477f,-.184f),
                            V(i*.067f+(id=="ayl"?.12f:0f),1.008f+.017f*i*i,-.197f),.066f,.004f);
                }
                if(id!="van")
                {
                    Bead(hair,0,1.666f,-.008f,.193f,.125f,.203f,0,12);
                    for(int i=-3;i<=3;i++)
                    {
                        int strand = i%2==0?bright:hair;
                        float x = i*.047f;
                        bool swept = id is "tess" or "cain" or "bol" or "vela";
                        float endY = swept?1.566f+.018f*i:1.595f+Mathf.Abs(i%2)*.029f;
                        if(id is "van" or "sera" or "pip" or "king" or "bor" or "lyra") endY=1.65f;
                        if(id=="kleen" && Mathf.Abs(i)<2) endY=1.659f;
                        Rod(strand,V(x,1.727f-.006f*i*i,.101f),V(x+(swept?.06f:i*.009f),endY,.195f-.006f*i*i),.053f,.003f);
                        if(id is "pip" or "kleen" or "ayl")
                            Rod(strand,V(x,1.706f,.02f),V(x*1.58f+.043f,1.814f-.016f*i*i,.062f),.059f,.002f);
                    }
                }
                foreach(int s in Sides)
                {
                    Bead(hair,s*.165f,1.591f,-.007f,.051f,.102f,.109f);
                    if (id=="mara" || id=="bor")
                        for(int i=0;i<5;i++)
                            Bead(i%2==0?hair:low,s*(.168f+.018f*Mathf.Sin(i)),1.66f-i*.058f,-.044f,.077f,.072f,.086f);
                    if(id=="vela")
                        for(int i=0;i<8;i++)
                            Bead(i%2==0?hair:low,s*(.145f+.039f*Mathf.Sin(.5f*i)),1.671f-i*.047f,.053f,.044f,.054f,.047f,i%2==0?35:-35);
                    if (longHair || beard)
                        Rod(hair,V(s*.141f,1.634f,.082f),V(.176f*s,longHair?1.287f:1.413f,.095f),.046f,.005f);
                    if (beard)
                    {
                        float end = id=="bor"?1.047f:id=="sera"?1.139f:id=="king"?1.292f:1.21f;
                        for(int i=0;i<4;i++)
                            Rod(i%2==0?hair:low,V(.04f*i*s,1.397f+i*.019f,.102f-i*.016f),
                                V(.026f*i*s,end+.011f*i*i,.202f-.006f*i*i),.056f,.005f);
                        Rod(bright,V(.014f*s,1.441f,.16f),V(.131f*s,1.406f,.109f),.022f,.011f);
                        if(id=="bor") Bead(Gold,.068f*s,1.189f,.161f,.032f,.022f,.035f);
                    }
                }
            }
        }
    }
}
