using UnityEngine;

namespace Dreamspace.Npcs
{
    public sealed partial class NpcAppearance
    {
        partial class Tailor
        {
            void Outfit()
            {
                joint = Joint.Feet;
                foreach (int s in Sides)
                {
                    Vector3 hip = V(.091f*s,.807f,0);
                    Vector3 knee = id=="iss" ? V(.137f*s,.725f,.347f) : V(.115f*s,.46f,.021f);
                    Vector3 ankle = id=="iss" ? V(.116f*s,.365f,.382f) : V(.113f*s,.118f,-.025f);
                    var trouser = ghost ? edge : Ink;
                    var boot = ghost ? clothColor : id is "dusk" or "kleen" ? 0x382735 : Leather;
                    Rod(trouser,hip,knee,.112f,.079f);
                    Rod(trouser,knee,ankle,.076f,.05f);
                    Vector3 cuff = Vector3.Lerp(ankle,knee,.755f);
                    Rod(boot,ankle,cuff,.066f,.092f,9);
                    Rod(ghost?trim:Brass,cuff-Vector3.up*.025f,cuff,.097f,.10f,9);
                    Bead(boot,ankle.x,ankle.y-.036f,ankle.z+.056f,.085f,.074f,.147f);
                    Bead(trouser,ankle.x,ankle.y-.088f,ankle.z+.056f,.09f,.03f,.151f);
                    if (armor)
                    {
                        Bead(Steel,knee.x,knee.y,knee.z+.059f,.081f,.092f,.051f);
                        Gem(Silver,knee.x,knee.y,knee.z+.102f,.042f);
                    }
                    if (ghost)
                    {
                        for(int i=0;i<5;i++) Gem(i%2==0?trim:stone,
                            s*(.215f+.063f*Mathf.Sin(i*2f)),.09f+i*.133f,.19f*Mathf.Cos(i*1.2f),.009f+i*.001f);
                    }
                }

                if (skirt)
                {
                    float hem = id=="mara"?.253f:.076f;
                    float radius = id=="lyra"?.354f:.305f;
                    Band(edge,hem,radius,.234f,.803f-hem,.186f-radius);
                    Band(clothColor,hem+.058f,radius,.238f,.764f-hem,.19f-radius);
                    Band(trim,hem+.024f,radius+.002f,.239f,.022f,-.004f);
                    for (int i=0;i<12;i++)
                    {
                        float angle = i*Mathf.PI/6f;
                        float x=Mathf.Sin(angle),z=Mathf.Cos(angle);
                        Rod(i%3==0?trim:Tint(clothColor,1.27f),
                            V((radius-.013f)*x,hem+.083f,.228f*z),V(.183f*x,.783f,.16f*z),.013f,.004f,5);
                        if (i%3==0) Gem(stone,x*(radius-.009f),hem+.119f,z*.227f,.023f);
                    }
                }
                else if(id=="iss")
                {
                    Bead(edge,0,.759f,-.015f,.192f,.107f,.165f);
                }
                else
                {
                    Band(edge,.598f,.232f,.171f,.275f,-.064f);
                    Band(clothColor,.625f,.233f,.174f,.249f,-.061f);
                    Band(trim,.617f,.234f,.175f,.011f);
                }
                joint = Joint.Chest;
                // Raised shoulders and a fitted waist, with enough overlap for breathing.
                Rings(armor?Steel:clothColor,Vector3.zero,Quaternion.identity,12,
                    V(.2f,.773f,.146f), V(.155f,.943f,.116f), V(.198f,1.126f,.138f),
                    V(.214f,1.222f,.127f), V(.172f,1.27f,.112f), V(.079f,1.314f,.086f));
                Band(skin,1.28f,.074f,.071f,.135f);
                Band(ghost?edge:Leather,.807f,.20f,.149f,.082f,-.009f);
                Band(trim,.854f,.196f,.148f,.014f);
                Bead(trim,0,.847f,.15f,.047f,.041f,.017f);
                Gem(stone,0,.85f,.165f,.022f);

                if (id is "pip" or "mara" or "bor")
                {
                    // Lace apron, with brass eyelets or a smith's reinforced bib.
                    int bib = id=="bor" ? 0x513027 : Parchment;
                    Rings(bib,V(0,0,.158f),Quaternion.identity,8,
                        V(.146f,id=="mara"?.405f:.541f,.037f),V(.134f,.77f,.025f),
                        V(.10f,.808f,.012f));
                    foreach(int s in Sides)
                    {
                        Rod(bib,V(.103f*s,.878f,.094f),V(.147f*s,1.237f,.079f),.036f,.026f);
                        Bead(trim,.141f*s,1.183f,.117f,.016f,.016f,.01f);
                    }
                    if(id=="bor") Bead(bib,0,1.031f,.101f,.15f,.168f,.051f);
                    if(id=="mara") Flask(-.174f,.78f,.121f);
                }
                else
                {
                    bool royal = id is "king" or "vela" or "cain" or "sorel";
                    int lining = royal||id=="sera" ? Parchment : armor ? Silver : edge;
                    foreach(int s in Sides)
                    {
                        Rod(lining,V(.156f*s,1.245f,.088f),V(0,1.013f,.119f),.061f,.018f);
                        Rod(trim,V(.181f*s,1.228f,.137f),V(.006f*s,.957f,.123f),.011f,.006f);
                        if (royal)
                        {
                            for(int i=0;i<3;i++)
                                Rod(Gold,V(.032f*s,1.026f-i*.04f,.125f),V(.139f*s,1.059f-i*.04f,.095f),.006f);
                        }
                    }
                    Gem(trim,0,1.15f,.163f,.051f);
                    Gem(stone,0,1.15f,.191f,.034f);
                    if (id=="king")
                    {
                        for(int i=-4;i<=4;i++)
                            Bead(Parchment,i*.06f,1.226f+.049f*Mathf.Cos(i*.64f),-.04f,.084f,.081f,.148f);
                    }
                    if (!ghost && id!="lyra")
                    {
                        int mantle = id=="bol" ? 0x274ea1 : edge;
                        Rings(mantle,V(0,1.224f,-.14f),Quaternion.Euler(11,0,0),12,
                            V(.309f,skirt?-1.053f:-.85f,.037f),V(.251f,-.457f,.064f),V(.226f,.046f,.06f));
                        Band(clothColor,1.249f,.187f,.128f,.058f,-.034f);
                        Band(trim,1.26f,.188f,.127f,.016f,-.012f);
                    }
                    if (id is "bol" or "kleen" or "dusk" or "ayl" or "less")
                    {
                        Band(clothColor,1.273f,.176f,.149f,.083f,-.053f);
                        Rod(clothColor,V(.117f,1.298f,.109f),V(.269f,1.063f,-.123f),.053f,.02f);
                        if(id=="dusk" || id=="ayl")
                        {
                            Rod(Leather,V(.183f,1.252f,.131f),V(-.147f,.881f,.117f),.034f);
                            Bead(Brass,.113f,1.167f,.159f,.037f,.025f,.011f,40);
                        }
                    }
                }
                if (id is "pip" or "bol" or "van" or "cain" or "sorel") Book(-.179f,.78f,.115f);
                if (id=="ayl") Quiver();
                if (id=="dusk" || id=="kleen") Dagger();
                if (id=="tess")
                {
                    Bead(Leather,-.162f,.78f,.146f,.079f,.086f,.061f);
                    Bead(Gold,-.162f,.789f,.184f,.053f,.054f,.032f);
                    Gem(stone,-.162f,.788f,.213f,.023f);
                }

                foreach (int s in Sides) Arm(s);
            }

            void Arm(int s)
            {
                joint = s>0?Joint.Left:Joint.Right;
                bool metal = id=="bor" && s<0;
                bool points = id=="less" && s>0;
                bool staff = s<0 && (id=="sera" || id=="van" || id=="sorel");
                bool lifted = staff || (s<0 && (id=="pip" || id=="mara" || id=="tess"));
                var a = V(.188f*s,1.234f,0);
                var b = V(.27f*s,.998f,-.018f);
                var c = V(.269f*s,.765f,.09f);
                if (lifted) c = V(.317f*s,1.042f,.214f);
                if (points) c = V(.235f*s,.865f,.252f);
                if (id=="iss")
                {
                    b = V(.24f*s,.991f,.103f);
                    c = V(.158f*s,.818f,.33f);
                }
                var hand = metal ? Steel : id=="dusk" ? Leather : skin;
                var sleeve = armor || metal ? Steel : id is "pip" or "mara" ? Parchment : clothColor;
                var lining = armor ? Silver : metal ? Brass : trim;
                Vector3 v = (b-a).normalized;
                Vector3 w = (c-b).normalized;
                Bead(sleeve,a.x,a.y,a.z,.091f,.082f,.107f);
                Rod(sleeve,a,b,.092f,.067f);
                Rod(lining,b-v*.044f,b,.075f,.077f);
                Bead(sleeve,b.x,b.y,b.z,.067f,.069f,.069f);
                bool robe = skirt && id!="mara";
                Rod(robe?sleeve:hand,b,c,.063f,robe?.105f:.045f);
                if (metal || armor || id is "dusk" or "ayl")
                {
                    Rod(metal||armor ? Steel : Leather,b+w*.05f,c,.078f,.055f);
                    Rod(lining,b+w*.042f,b+w*.063f,.082f,.082f);
                    Rod(lining,c-w*.027f,c,.066f,.065f);
                }
                if (robe) Rod(lining,c-w*.023f,c,.108f,.108f);
                if (metal)
                {
                    for(int i=0;i<3;i++)
                    {
                        Vector3 p = b+w*(.087f+.046f*i);
                        Gem(stone,p.x,p.y,p.z+.07f,.016f);
                    }
                }
                if (armor)
                {
                    var cap = a+v*.074f;
                    Rod(Silver,cap-v*.101f,cap,.094f,.13f,9);
                    Rod(Gold,cap-v*.025f,cap,.137f,.137f,9);
                    Gem(stone,cap.x,cap.y+.036f,.129f,.026f);
                }
                var palm = c+w*.054f;
                Bead(hand,palm.x,palm.y,palm.z,.049f,.051f,.054f);
                Bead(hand,palm.x-s*.041f,palm.y+.011f,palm.z+.021f,.019f,.031f,.023f,-s*25);
                for(int i=0;i<4;i++)
                {
                    Vector3 p=palm+V((i-1.5f)*.018f,0,0);
                    Rod(hand,p,p+w*(points && i==0?.149f:.078f-i*.005f),.014f,.012f,5);
                }
                if (points)
                    for(int i=0;i<3;i++) Rod(shade,palm+V(-.019f,.032f-i*.011f,.034f),
                        palm+V(.028f,.017f-i*.011f,.037f),.003f);
                if (staff) Staff(palm);
                else if (lifted) Flask(palm.x,palm.y+.033f,palm.z+.013f);
                if (metal)
                {
                    Rod(Leather,palm-V(0,.128f,0),palm+V(0,.205f,0),.021f);
                    Rod(Steel,palm+V(-.138f,.184f,0),palm+V(.138f,.184f,0),.079f,-1f,6);
                    Gem(Aqua,palm.x,palm.y+.183f,palm.z+.07f,.033f);
                }
            }

            void Staff(Vector3 p)
            {
                float h = id=="van" ? 1.544f : 1.784f;
                Rod(Leather,V(p.x,.069f,p.z),V(p.x,h,p.z),.024f,.019f);
                Rod(trim,V(p.x,.053f,p.z),V(p.x,.17f,p.z),.009f,.029f);
                Rod(trim,V(p.x,h-.15f,p.z),V(p.x,h,p.z),.022f,.043f);
                for(int i=0;i<8;i++)
                {
                    Vector3 Arc(int j) => V(p.x+.088f*Mathf.Sin(j*Mathf.PI/4),h+.09f-.1f*Mathf.Cos(j*Mathf.PI/4),p.z);
                    Rod(trim,Arc(i),Arc(i+1),.012f);
                }
                Gem(stone,p.x,h+.089f,p.z,.044f);
                Gem(Pearl,p.x,h+.096f,p.z+.027f,.011f);
            }

            void Flask(float x,float y,float z)
            {
                Bead(stone,x,y,z,.048f,.062f,.048f);
                Rod(stone,V(x,y,z),V(x,y+.083f,z),.023f);
                Rod(Brass,V(x,y+.062f,z),V(x,y+.098f,z),.026f);
                Bead(Pearl,x-.018f,y+.018f,z+.041f,.008f,.015f,.005f);
            }

            void Book(float x,float y,float z)
            {
                Rod(Parchment,V(x,y-.091f,z),V(x,y+.092f,z),.091f,-1f,4);
                foreach(int s in Sides)
                {
                    float dz = z+.04f*s;
                    Rod(edge,V(x,y-.106f,dz),V(x,y+.101f,dz),.094f,-1f,4);
                }
                Gem(trim,x,y,z+.128f,.024f);
            }

            void Dagger()
            {
                var a=V(.173f,.84f,.11f);
                var b=V(.227f,.444f,.055f);
                Rod(Leather,a,b,.043f,.011f,6);
                Rod(Silver,a+V(-.082f,0,0),a+V(.082f,0,0),.016f);
                Rod(Leather,a,a+V(0,.152f,0),.021f);
                Gem(stone,a.x,a.y+.157f,a.z,.025f);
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
