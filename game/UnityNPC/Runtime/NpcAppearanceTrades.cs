using UnityEngine;

namespace Dreamspace.Npcs
{
    public sealed partial class NpcAppearance
    {
        partial class Tailor
        {
            void Disc(int dye,Vector3 center,float r,float depth=.012f)
            {
                Rod(dye,center-V(0,0,depth),center+V(0,0,depth),r,r,24);
            }

            void Hoop(int dye,Vector3 p,float r,float wire)
            {
                const int count=26;
                Vector3 Arc(int i) => p+V(Mathf.Cos(i*2*Mathf.PI/count),Mathf.Sin(i*2*Mathf.PI/count),0)*r;
                for(int i=0;i<count;i++) Rod(dye,Arc(i),Arc(i+1),wire,wire,6);
            }

            // Six independent face normals keep hand tools crisp where the timber meets metal.
            void Block(int dye,Vector3 p,float width,float height,float depth)
            {
                Vector3 x=Vector3.right*(width*.5f),y=Vector3.up*(height*.5f),z=Vector3.forward*(depth*.5f);
                void Side(Vector3 center,Vector3 a,Vector3 b)
                {
                    int i=Vertex(center-a-b,dye);
                    Vertex(center+a-b,dye);
                    Vertex(center+a+b,dye);
                    Vertex(center-a+b,dye);
                    Quad(i,i+1,i+2,i+3);
                }
                Side(p+z,x,y);Side(p-z,y,x);
                Side(p+x,y,z);Side(p-x,z,y);
                Side(p+y,z,x);Side(p-y,x,z);
            }

            void TradeHat()
            {
                switch(id)
                {
                    case "miner":
                        Bead(DarkSteel,0,1.678f,0,.229f,.155f,.217f,0,24);
                        Band(Brass,1.594f,.244f,.245f,.021f);
                        Band(Leather,1.618f,.226f,.21f,.063f);
                        Disc(Brass,V(0,1.654f,.209f),.073f,.036f);
                        Disc(stone,V(0,1.654f,.247f),.056f);
                        Disc(Pearl,V(0,1.654f,.261f),.042f);
                        break;
                    case "farm":
                    case "fish":
                    case "guide":
                    case "alch":
                        int felt=id=="farm"?0xe4b366:edge;
                        float rim=id=="guide"?.313f:id=="alch"?.337f:.363f;
                        Rings(felt,Vector3.zero,Quaternion.identity,32,V(rim,1.59f,rim),
                            V(rim,1.616f,rim),V(.224f,1.656f,.219f),V(.203f,1.803f,.193f),V(.144f,1.84f,.142f));
                        Band(id=="farm"?Leather:clothColor,1.667f,.223f,.216f,.062f,-.006f);
                        if(id=="alch")
                        {
                            Rings(edge,Vector3.zero,Quaternion.identity,24,V(.217f,1.723f,.211f),
                                V(.1f,1.988f,.109f),V(.041f,2.08f,.041f));
                            Sweep(edge,V(0,2.045f,0),V(.132f,2.231f,0),V(.254f,2.071f,0),.072f,.081f,.19f);
                            Rod(Gold,V(.248f,2.077f,0),V(.25f,2.011f,0),.005f);
                            Bead(Brass,.252f,2.07f,0,.016f,.015f,.016f);
                            Gem(stone,.25f,2.005f,0,.029f);
                        }
                        if(id=="guide")
                            Sweep(Pearl,V(.156f,1.667f,.165f),V(.269f,1.824f,.125f),
                                V(.274f,1.997f,.051f),.044f,.021f);
                        Disc(Brass,V(.156f,1.686f,.149f),.033f,.023f);
                        Gem(trim,.156f,1.686f,.168f,.034f);
                        break;
                    case "press":
                    case "crier":
                        Bead(edge,0,1.736f,-.011f,.243f,.122f,.227f,16,20);
                        Band(clothColor,1.602f,.206f,.199f,.056f,.021f);
                        Bead(edge,0,1.609f,.16f,.203f,.021f,.126f);
                        Disc(trim,V(.112f,1.686f,.205f),.036f);
                        if(id=="press")
                        {
                            Block(Parchment,V(-.093f,1.699f,.225f),.119f,.114f,.008f);
                            for(int i=0;i<3;i++)
                                Block(Ink,V(-.093f,1.732f-i*.019f,.231f),.085f,.006f,.004f);
                        }
                        break;
                    case "cook":
                        Band(Pearl,1.599f,.212f,.204f,.23f,.014f);
                        Band(Linen,1.607f,.217f,.208f,.019f);
                        for(int i=0;i<10;i++)
                        {
                            float a=i*.2f*Mathf.PI;
                            Bead(Pearl,.174f*Mathf.Sin(a),1.864f,.168f*Mathf.Cos(a),.116f,.164f,.114f);
                        }
                        Bead(Pearl,0,1.933f,0,.198f,.122f,.188f);
                        break;
                    case "chronus":
                        Lens(.064f,1.496f,.187f,.048f,false);
                        Sweep(Brass,V(.104f,1.469f,.19f),V(.191f,1.374f,.179f),V(.182f,1.225f,.127f),.005f,.004f,.86f);
                        Gem(Gold,.182f,1.224f,.128f,.017f);
                        break;
                    case "silens":
                        for(int i=-2;i<=2;i++)
                            Gem(Parchment,i*.025f,1.614f+.014f*Mathf.Abs(i),.162f-.002f*i*i,i==0?.014f:.007f);
                        break;
                    case "carp":
                        Band(0xbf5737,1.603f,.198f,.184f,.051f,0);
                        Rod(Gold,V(.162f,1.473f,.068f),V(.204f,1.732f,.014f),.008f);
                        break;
                }
            }

            void TradeDress()
            {
                if(id=="vesper")
                {
                    // Silens remembers six silver bells and a seventh, empty hook.
                    for(int i=-3;i<=3;i++)
                    {
                        Vector3 h=V(i*.035f,1.283f+i*i*.006f,.181f-.004f*i*i);
                        Sweep(Gold,h+V(0,.045f,-.05f),h-V(0,.02f,0),h+V(.008f,0,.011f),.003f,.003f,.75f);
                        if(i==3)continue;
                        Rings(Silver,h,Quaternion.identity,12,V(.017f,-.028f,.017f),
                            V(.011f,-.022f,.011f),V(.01f,-.008f,.01f),V(.004f,0,.004f));
                        Bead(Brass,h.x,h.y-.029f,h.z,.007f,.009f,.007f);
                    }
                }
                if(id=="farm")
                {
                    // A prize rosette with two tails, pinned to the work apron.
                    Vector3 pin=V(.093f,1.208f,.154f);
                    for(int i=0;i<12;i++)
                    {
                        float a=i*Mathf.PI/6f;
                        Bead(i%2==0?0x326dcc:0x183c83,pin.x+.024f*Mathf.Sin(a),pin.y+.024f*Mathf.Cos(a),pin.z,.009f,.018f,.009f,-i*30);
                    }
                    foreach(int s in Sides) Sweep(0x2853a1,pin,pin+V(s*.017f,-.048f,0),
                        pin+V(s*.028f,-.099f,0),.013f,.004f,.92f);
                    Disc(Gold,pin+V(0,0,.012f),.018f);
                }
                if(id=="fish")
                {
                    // The open net hangs from the creel at Nell's hip.
                    for(int s=-1;s<=1;s+=2)
                        for(int k=0;k<5;k++)
                        {
                            float x=.104f+k*.023f;
                            Seam(Linen,new[]{V(x,.812f,.167f),V(x-s*.029f,.74f,.187f),
                                V(x+s*.022f,.669f,.199f),V(x-s*.031f,.619f,.206f)},.0024f);
                        }
                }
                if(id=="silens" || id=="chronus" || id=="vesper" || id=="tess")
                {
                    for(int i=-10;i<=10;i++)
                    {
                        float t=i*.1f;
                        Bead(i%3==0?trim:id=="silens"?Mahogany:stone,t*.129f,1.184f+.186f*t*t,
                            .168f-.061f*t*t,.01f,.011f,.01f);
                    }
                    if(id=="silens")
                        Sweep(trim,V(.177f,1.389f,.053f),V(.008f,1.286f,.238f),V(-.127f,.998f,.06f),.052f,.018f,.57f);
                }
                if(id=="miner")
                {
                    // The last, smaller hook belongs to Orra's daughter.
                    for(int i=0;i<13;i++)
                    {
                        float a=(i-6)*.187f;
                        Vector3 p=V(.214f*Mathf.Sin(a),.954f,.15f*Mathf.Cos(a));
                        float h=i==12?.023f:.046f;
                        Rod(Brass,p,p-V(0,h,0),.004f);
                        Sweep(Gold,p-V(0,h,0),p+V(.01f,-h-.022f,.009f),p+V(.016f,-h+.002f,.016f),.004f,.004f,.7f);
                    }
                }
                if(id=="wood")
                {
                    for(int i=-3;i<=3;i++)
                    {
                        float x=.043f*i;
                        Rod(edge,V(x,1.005f,.126f-.005f*i*i),V(x,1.343f,.149f-.005f*i*i),.008f);
                    }
                    for(int i=0;i<5;i++)
                        Band(edge,1.041f+i*.062f,.153f+.007f*i,.123f+.004f*i,.016f);
                }
                if(id=="fish" || id=="guide" || id=="crier" || id=="carp")
                {
                    Block(Leather,V(.135f,.859f,.119f),.161f,.142f,.092f);
                    Block(Mahogany,V(.135f,.881f,.174f),.153f,.068f,.014f);
                    foreach(int s in Sides)
                    {
                        float x=.135f+s*.053f;
                        Block(Leather,V(x,.901f,.099f),.023f,.13f,.059f);
                        Block(Brass,V(x,.859f,.184f),.024f,.007f,.006f);
                        Block(Brass,V(x,.894f,.184f),.024f,.007f,.006f);
                        Block(Leather,V(x,.873f,.184f),.016f,.083f,.004f);
                    }
                    Disc(Brass,V(.135f,.856f,.189f),.014f);
                    if(id=="crier" || id=="guide")
                        for(int i=0;i<3;i++) Rod(Parchment,V(.092f+.037f*i,.848f,.14f),V(.095f+.043f*i,1.037f+.026f*i,.15f),.017f);
                }
                if(id=="cook")
                    foreach(int s in Sides) for(int i=0;i<4;i++)
                        Disc(Mahogany,V(.049f*s,1.059f+i*.055f,.151f),.009f);
                if(id=="alch")
                {
                    Block(Mahogany,V(.11f,.904f,.125f),.161f,.059f,.073f);
                    Block(Leather,V(.11f,.879f,.191f),.16f,.023f,.013f);
                    for(int i=0;i<3;i++)
                    {
                        float x=.058f+i*.052f;
                        Bead(i==0?Aqua:i==1?stone:Violet,x,.888f,.162f,.024f,.051f,.026f);
                        Rod(Gold,V(x,.919f,.162f),V(x,.957f,.157f),.014f);
                    }
                }
            }

            void TradeTool(Vector3 p)
            {
                Vector3 head=p+V(0,.309f,0);
                int oak=0x855038;
                if(id is "miner" or "wood" or "farm" or "carp")
                {
                    Rod(Mahogany,p-V(0,.078f,0),p+V(0,.076f,0),.025f,.024f,12);
                    for(int i=0;i<4;i++)
                    {
                        var ring=p+V(0,i<2?-.079f+i*.015f:.057f+.015f*(i-2),0);
                        Rod(Brass,ring,ring+V(0,.009f,0),.026f);
                    }
                    Rod(Brass,head-V(0,.09f,0),head-V(0,.021f,0),.025f,.032f,12);
                }
                switch(id)
                {
                    case "miner":
                        Rod(oak,p-V(0,.521f,0),head,.021f,.017f,12);
                        Block(Brass,head,.082f,.085f,.068f);
                        Disc(DarkSteel,head+V(0,0,.035f),.028f);
                        Gem(Silver,head.x,head.y,head.z+.049f,.016f);
                        foreach(int s in Sides)
                        {
                            Sweep(Steel,head,head+V(.158f*s,.015f,0),head+V(.242f*s,-.124f,0),.031f,.031f);
                            Sweep(Silver,head+V(0,.019f,.012f),head+V(.158f*s,.038f,.012f),
                                head+V(.242f*s,-.124f,.009f),.005f,.007f);
                        }
                        break;
                    case "wood":
                        Rod(oak,p-V(0,.497f,0),head+V(0,.044f,0),.022f,.027f,14);
                        Block(DarkSteel,head,.171f,.095f,.071f);
                        Fabric(Steel,Steel,new[]{head+V(-.197f,-.133f,0),head+V(-.235f,-.043f,0),head+V(-.228f,.074f,0)},
                            new[]{head+V(-.046f,-.028f,0),head+V(-.041f,0,0),head+V(-.055f,.049f,0)});
                        Sweep(Silver,head+V(-.197f,-.133f,0),head+V(-.246f,-.05f,0),head+V(-.228f,.074f,0),.014f,.012f,.5f);
                        Disc(Brass,head+V(0,0,.039f),.019f);
                        break;
                    case "fish":
                        var tip=p+V(-.121f,.716f,0);
                        Rod(oak,p-V(0,.366f,0),p,.016f);
                        Sweep(oak,p,p+V(.01f,.448f,0),tip,.016f,.015f,.22f);
                        Disc(Brass,p+V(0,-.117f,.018f),.045f);
                        Disc(DarkSteel,p+V(0,-.117f,.04f),.025f);
                        var hook=tip-V(0,.802f,0);
                        Rod(Pearl,tip,hook,.003f);
                        Bead(0xcc382b,hook.x,hook.y+.112f,hook.z,.019f,.034f,.021f);
                        Sweep(Silver,hook,hook+V(-.058f,-.048f,0),hook+V(-.041f,.024f,0),.005f,.005f);
                        break;
                    case "farm":
                        Rod(oak,p-V(0,.915f,0),head,.015f,.022f);
                        Block(Steel,head,.217f,.028f,.024f);
                        for(int i=-1;i<=1;i++)
                            Rod(Steel,head+V(i*.098f,0,0),head+V(i*.118f,.231f,0),.015f,.002f);
                        break;
                    case "alch":
                        Rings(0x489ce5,p,Quaternion.identity,20,V(.041f,0,.041f),V(.078f,.055f,.078f),
                            V(.068f,.102f,.068f),V(.022f,.138f,.022f),V(.025f,.216f,.025f));
                        Rod(Brass,p+V(0,.174f,0),p+V(0,.201f,0),.034f);
                        Rod(oak,p+V(0,.199f,0),p+V(0,.231f,0),.018f);
                        Sweep(Aqua,p+V(-.053f,.039f,.057f),p+V(-.055f,.099f,.067f),p+V(-.023f,.119f,.057f),.007f,.005f);
                        Gem(Pearl,p.x,p.y+.064f,p.z+.077f,.015f);
                        break;
                    case "carp":
                        Rod(oak,p-V(0,.117f,0),head,.019f);
                        Block(Steel,head,.154f,.051f,.04f);
                        Block(Silver,head-V(.083f,0,0),.022f,.071f,.051f);
                        for(int s=-1;s<=1;s+=2) Sweep(Steel,head+V(.061f,0,s*.01f),head+V(.111f,0,s*.01f),
                            head+V(.134f,-.063f,s*.022f),.021f,.012f);
                        break;
                    case "guide":
                        var dial=p+V(0,.119f,0);
                        Rod(Mahogany,p-V(0,.088f,0),dial,.018f,.023f);
                        Rod(Gold,p-V(0,.092f,0),p-V(0,.077f,0),.024f);
                        Disc(Brass,dial,.087f,.018f);
                        Disc(Parchment,dial+V(0,0,.021f),.077f,.005f);
                        Hoop(Gold,dial+V(0,0,.025f),.078f,.005f);
                        for(int i=0;i<16;i++)
                        {
                            float a=i*Mathf.PI/8f;
                            var point=V(Mathf.Sin(a),Mathf.Cos(a),0);
                            Rod(Ink,dial+point*.069f+V(0,0,.028f),dial+point*(i%4==0?.049f:.059f)+V(0,0,.028f),.002f);
                        }
                        foreach(int s in Sides) Rod(s>0?0xad3329:Ink,dial+V(0,0,.035f),dial+V(.033f*s,.051f*s,.035f),.012f,.001f,4);
                        break;
                    case "cook":
                        Rod(oak,p-V(0,.067f,0),head,.016f,.021f);
                        Bead(0xab6e38,head.x,head.y,head.z,.059f,.085f,.027f);
                        Bead(Mahogany,head.x,head.y+.007f,head.z+.009f,.047f,.071f,.021f);
                        foreach(int s in Sides)
                        {
                            Sweep(0x3162b8,head-V(0,.091f,0),head+V(.049f*s,-.149f,0),
                                head+V(.028f*s,-.207f,0),.015f,.006f,.83f);
                        }
                        Disc(Gold,head+V(0,-.095f,.021f),.016f);
                        break;
                    case "crier":
                    case "clerk":
                        if(id=="clerk")
                        {
                            Rod(Parchment,p-V(0,.133f,0),head,.035f);
                            Rod(edge,p+V(0,.088f,0),p+V(0,.133f,0),.037f);
                            Disc(0xb42221,p+V(0,.105f,.034f),.025f);
                            Gem(Gold,p.x,p.y+.105f,p.z+.046f,.014f);
                            break;
                        }
                        Block(Linen,p+V(0,.082f,0),.191f,.259f,.028f);
                        Block(Parchment,p+V(.041f,.124f,.021f),.188f,.254f,.012f);
                        for(int i=0;i<9;i++)
                            Block(i==0?edge:Leather,p+V(.041f,.225f-.024f*i,.029f),i==8?.064f:.149f,i==0?.016f:.004f,.002f);
                        break;
                    case "press":
                        Rod(Brass,p-V(0,.117f,0),head,.005f,.009f);
                        Rod(Mahogany,p-V(0,.062f,0),p+V(0,.093f,0),.012f);
                        Rod(Gold,p-V(0,.066f,0),p-V(0,.058f,0),.016f);
                        foreach(int s in Sides)
                            for(int i=0;i<13;i++) Sweep(Pearl,p+V(0,.088f+.017f*i,0),
                                p+V((.054f-.0028f*i)*s,.128f+.017f*i,0),
                                p+V(s*(.042f-.00345f*i),.164f+.017f*i,0),.011f,.006f);
                        break;
                    case "chronus":
                        foreach(float h in new[]{.025f,.32f})
                            Rod(Gold,p+V(0,h,0),p+V(0,h+.022f,0),.115f,.109f,18);
                        for(int i=0;i<4;i++)
                        {
                            Vector3 offset=V(i%2==0?-.072f:.072f,0,i<2?-.059f:.059f);
                            Rod(Brass,p+offset+V(0,.04f,0),p+offset+V(0,.324f,0),.007f);
                        }
                        Rings(0x5798aa,p,Quaternion.identity,20,V(.073f,.045f,.073f),V(.071f,.084f,.071f),
                            V(.009f,.182f,.009f),V(.074f,.283f,.074f),V(.074f,.322f,.074f));
                        Rod(stone,p+V(0,.05f,0),p+V(0,.143f,0),.083f,.031f);
                        Rod(stone,p+V(0,.184f,0),p+V(0,.263f,0),.014f,.063f);
                        break;
                    case "silens":
                        var circle=p-V(0,.106f,0);
                        Hoop(Leather,circle,.106f,.004f);
                        for(int i=0;i<20;i++)
                        {
                            float a=i*Mathf.PI*.1f;
                            Bead(i%5==0?Gold:Mahogany,circle.x+.106f*Mathf.Sin(a),circle.y+.106f*Mathf.Cos(a),p.z,.014f,.014f,.014f);
                        }
                        Gem(stone,circle.x,circle.y-.129f,p.z,.019f);
                        break;
                    case "vesper":
                        // A portable pair of scales. The pans hang from the crossbeam.
                        Rod(Gold,p-V(0,.122f,0),head+V(0,.075f,0),.012f);
                        Rod(Brass,head-V(.165f,0,0),head+V(.165f,0,0),.009f);
                        Gem(stone,head.x,head.y+.078f,head.z,.028f);
                        foreach(int s in Sides)
                        {
                            var pan=head+V(.15f*s,-.182f+s*.024f,0);
                            for(int i=0;i<3;i++)
                                Rod(Gold,head+V(.15f*s,0,0),pan+V(.068f*Mathf.Cos(i*2.0944f),0,.068f*Mathf.Sin(i*2.0944f)),.0026f);
                            Rod(Brass,pan-V(0,.032f,0),pan,.02f,.076f,20);
                            if(s>0) Gem(stone,pan.x,pan.y+.024f,pan.z,.023f);
                        }
                        break;
                }
            }
        }
    }
}
