using UnityEngine;
using UnityEngine.UI;
using Page = Dreamspace.Player.Grimoire.Page;

namespace Dreamspace.Player
{
    // One small ink illustration per open book. The same canvas draws it in both views.
    [AddComponentMenu(""), RequireComponent(typeof(CanvasRenderer))]
    public sealed class FolioSeal : MaskableGraphic
    {
        public Page leaf;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var box=rectTransform.rect;
            float scale=box.width/128f;
            Color32 ink=new Color32(21,65,71,255), brass=new Color32(166,111,50,255);
            Color32 gold=new Color32(246,195,109,255), cream=new Color32(255,241,202,255);
            Color32 blue=new Color32(118,210,200,255);

            void Vertex(Vector2 p,Color32 c) => mesh.AddVert(box.center+p*scale,c,Vector2.zero);
            void Triangle(Vector2 a,Vector2 b,Vector2 c,Color32 tint)
            {
                int n=mesh.currentVertCount;
                Vertex(a,tint);Vertex(b,tint);Vertex(c,tint);
                mesh.AddTriangle(n,n+1,n+2);
            }
            void Line(Vector2 a,Vector2 b,float width,Color32 c)
            {
                var side=Vector2.Perpendicular(b-a).normalized*width*.5f;
                int n=mesh.currentVertCount;
                Vertex(a+side,c);Vertex(b+side,c);Vertex(b-side,c);Vertex(a-side,c);
                mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
            }
            Vector2 Polar(float angle) => new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            void Disc(float x,float y,float r,Color32 c)
            {
                int steps=r>25 ? 80 : 32;
                var center=new Vector2(x,y);
                var last=center+Vector2.right*r;
                for(int i=1;i<=steps;i++)
                {
                    var next=center+Polar(i*2*Mathf.PI/steps)*r;
                    Triangle(center,last,next,c);
                    last=next;
                }
            }
            void Star(float x,float y,float r,Color32 c)
            {
                var center=new Vector2(x,y);
                for(int i=0;i<4;i++)
                {
                    var ray=Polar(i*Mathf.PI*.5f)*r;
                    var wing=Vector2.Perpendicular(ray)*.27f;
                    Triangle(center-wing,center+wing,center+ray,c);
                }
            }
            void Tide(float y)
            {
                for(int i=-30;i<30;i+=2)
                    Line(new Vector2(i,y+Mathf.Sin(i*.21f)*2.8f),new Vector2(i+2,y+Mathf.Sin((i+2)*.21f)*2.8f),3,blue);
            }

            Disc(0,0,57,brass);
            Disc(0,0,55,cream);
            Disc(0,0,52,ink);
            for(int i=0;i<48;i++)
            {
                var d=Polar(i*Mathf.PI/24);
                if(i%12==0)Star(d.x*54,d.y*54,10,brass);
                else Line(d*(i%3==0?42:46),d*49,2,gold);
            }

            switch(leaf)
            {
                case Page.Path:
                    Disc(0,12,17,gold);
                    Triangle(new(-38,-6),new(-19,18),new(0,-6),blue);
                    Triangle(new(-14,-6),new(12,19),new(39,-6),ink);
                    Line(new(-12,-5),new(12,19),3,cream);
                    Line(new(12,19),new(35,-4),3,cream);
                    Line(new(-34,-6),new(34,-6),3,gold);
                    Triangle(new(8,-7),new(-15,-21),new(-3,-21),cream);
                    Triangle(new(-15,-20),new(13,-35),new(-4,-20),cream);
                    Star(-26,23,6,cream);
                    break;
                case Page.Bell:
                    Disc(0,26,7,gold);Disc(0,26,4,ink);
                    Disc(0,-21,7,gold);Disc(0,5,17,cream);
                    Triangle(new(-25,-16),new(-13,16),new(8,-16),cream);
                    Triangle(new(25,-16),new(13,16),new(-8,-16),cream);
                    Line(new(-26,-19),new(26,-19),5,gold);
                    Line(new(10,10),new(15,-11),4,brass);
                    Star(-28,9,9,blue);Star(28,14,6,blue);
                    break;
                case Page.Ferry:
                    Triangle(new(-25,-3),new(-2,30),new(-2,-3),cream);
                    Triangle(new(3,-3),new(3,22),new(25,-3),gold);
                    Triangle(new(-32,-7),new(32,-7),new(-7,-20),gold);
                    Star(21,23,8,cream);
                    Tide(-20);Tide(-28);
                    break;
                case Page.Hilt:
                    Star(0,21,15,blue);
                    Line(new(0,-28),new(0,4),10,gold);
                    for(int i=0;i<3;i++)Line(new(-5,-10-i*6),new(5,-5-i*6),2,ink);
                    Line(new(-25,2),new(25,2),6,cream);
                    Disc(-25,2,5,gold);Disc(25,2,5,gold);
                    Disc(0,2,9,brass);Disc(0,2,5,blue);
                    Disc(0,-28,6,cream);
                    break;
                case Page.Homeward:
                    Disc(-4,10,23,gold);Disc(5,17,22,ink);
                    Star(10,13,14,cream);Star(26,0,5,gold);
                    Tide(-20);Tide(-28);
                    break;
                case Page.Record:
                    Triangle(new(-18,-20),new(-6,19),new(29,30),cream);
                    Triangle(new(-10,-16),new(29,30),new(18,0),gold);
                    Line(new(-25,-28),new(18,19),3,ink);
                    Line(new(-27,-29),new(-13,-12),3,gold);
                    Line(new(-10,-27),new(20,-27),3,blue);
                    Star(-20,12,10,blue);
                    break;
            }
        }
    }
}
