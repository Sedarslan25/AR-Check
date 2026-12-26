using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace G24
{
    public sealed partial class ARRaycastPlacement
    {
        static readonly string[] shapes = {"Küp","Küre","Piramit","Silindir"};
        static readonly Color32[] colors = {
            new Color32(72,238,199,255),new Color32(82,160,255,255),
            new Color32(181,134,255,255),new Color32(255,107,129,255),
            new Color32(255,193,74,255),new Color32(244,248,255,255)};
        readonly Mesh[] geometry = new Mesh[4];
        readonly Texture2D[] icons = new Texture2D[4];
        int shape, paint;
        GameObject selected;
        Vector2 down;
        bool pending, multi;
        float distance, initialSize;
        MaterialPropertyBlock tint;

        void OnDestroy()
        {
            foreach(var ring in rings) if(ring) Destroy(ring);
            for(int i=1;i<geometry.Length;i++) if(geometry[i]) Destroy(geometry[i]);
        }
        void Colorize(GameObject obj)
        {
            tint.SetColor("_BaseColor", colors[paint]);
            tint.SetColor("_Color", colors[paint]);
            obj.GetComponent<Renderer>().SetPropertyBlock(tint);
        }

        Mesh MakeMesh(int index)
        {
            if(index==0) return placementPrefab.GetComponent<MeshFilter>().sharedMesh;
            if(geometry[index]) return geometry[index];
            var v = new List<Vector3>();
            var tris = new List<int>();
            void Face(Vector3 a,Vector3 b,Vector3 c)
            {
                if(Vector3.Dot(Vector3.Cross(b-a,c-a),a+b+c)<0){var tmp=b;b=c;c=tmp;}
                int k=v.Count;
                v.Add(a);v.Add(b);v.Add(c);
                tris.Add(k);tris.Add(k+1);tris.Add(k+2);
            }
            Vector3 Ring(int i,float y,float radius)
            {
                float angle = 2*Mathf.PI*i/32;
                return new Vector3(radius*Mathf.Cos(angle),y,radius*Mathf.Sin(angle));
            }
            Vector3 Sphere(int i,int j)
            {
                if(j==0) return Vector3.down*.5f;
                if(j==16) return Vector3.up*.5f;
                float a=Mathf.PI*(j/16f-.5f);
                return Ring(i,.5f*Mathf.Sin(a),.5f*Mathf.Cos(a));
            }
            if(index==2)
            {
                Vector3[] corners={new Vector3(-.5f,-.5f,-.5f),new Vector3(.5f,-.5f,-.5f),
                    new Vector3(.5f,-.5f,.5f),new Vector3(-.5f,-.5f,.5f)};
                for(int i=0;i<4;i++) Face(corners[i],corners[(i+1)%4],Vector3.up*.5f);
                Face(corners[0],corners[1],corners[2]); Face(corners[2],corners[3],corners[0]);
            }
            else for(int i=0;i<32;i++)
            {
                if(index==1)
                {
                    for(int j=0;j<16;j++)
                    {
                        var a=Sphere(i,j);var b=Sphere(i+1,j);
                        var c=Sphere(i+1,j+1);var d=Sphere(i,j+1);
                        if(j>0) Face(a,b,c);
                        if(j<15) Face(a,c,d);
                    }
                }
                else
                {
                    var a=Ring(i,-.5f,.4f);var b=Ring(i+1,-.5f,.4f);
                    var c=b+Vector3.up;var d=a+Vector3.up;
                    Face(a,b,c); Face(a,c,d);
                    Face(a,b,Vector3.down*.5f); Face(c,d,Vector3.up*.5f);
                }
            }
            var mesh=new Mesh { name=shapes[index] };
            mesh.SetVertices(v); mesh.SetTriangles(tris,0);
            if(index==1) mesh.normals=v.ConvertAll(x=>x.normalized).ToArray();
            else mesh.RecalculateNormals();
            geometry[index]=mesh;
            return mesh;
        }

        void Place(Pose pose)
        {
            var obj=Instantiate(placementPrefab,pose.position+pose.rotation*Vector3.up*.06f,pose.rotation);
            obj.name=shapes[shape];
            obj.transform.localScale=Vector3.one*.12f;
            if(shape!=0)
            {
                obj.GetComponent<BoxCollider>().enabled=false;
                var mesh=MakeMesh(shape);
                obj.GetComponent<MeshFilter>().sharedMesh=mesh;
                obj.AddComponent<MeshCollider>().sharedMesh=mesh;
            }
            Colorize(obj);
            selected=obj;
            Celebrate(obj);
            markers.Add(obj);
        }

        bool Pick(Vector2 point)
        {
            var cam=Camera.main;
            if(!cam) return false;
            var ray=cam.ScreenPointToRay(point);
            float near=cam.farClipPlane;
            GameObject picked=null;
            foreach(var obj in markers)
            {
                if(!obj) continue;
                Collider col=obj.GetComponent<MeshCollider>();
                if(!col) col=obj.GetComponent<BoxCollider>();
                if(col && col.Raycast(ray,out RaycastHit hit,near)){near=hit.distance;picked=obj;}
            }
            if(!picked) return false;
            selected=picked;
            shape=System.Array.IndexOf(shapes,picked.name);
            picked.GetComponent<Renderer>().GetPropertyBlock(tint);
            paint=Mathf.Max(0,System.Array.IndexOf(colors,(Color32)tint.GetColor("_BaseColor")));
            lastResult=picked.name+" seçildi. Renk seç veya iki parmakla boyutlandır.";
            return true;
        }

        bool Toolbar(Vector2 p,Rect foot,float u)
        {
            float x=(p.x-foot.x)/u-10, y=(p.y-foot.y)/u, w=foot.width/u-20;
            if(x<0 || x>=w) return false;
            if(y>=56 && y<104)
            {
                shape=(int)(x*4/w);
                selected=null;
                lastResult=shapes[shape]+" hazır. Renk seçip yüzeye dokun.";
                return true;
            }
            if(y>=104 && y<150)
            {
                paint=(int)(x*colors.Length/w);
                if(selected) Colorize(selected);
                lastResult=selected ? selected.name+" rengi değişti." : "Renk seçildi. Yüzeye dokun.";
                return true;
            }
            return false;
        }

        bool InScene(Vector2 p)
        {
            LayoutPanel(out var h,out var f,out float u);
            return page==View.Camera && ControlArea().Contains(p) &&
                Screen.height-p.y>h.yMax && Screen.height-p.y<(issue!=LabIssue.None && !details ? Hint(f,u).y : f.y);
        }
        void OnApplicationFocus(bool focus) { pending=multi=false; distance=0; }

        bool TryGetPlacementInput(out Vector2 point)
        {
            point=default;
            var ts=Touchscreen.current;
            if(ts!=null)
            {
                int n=0;Vector2 a=default,b=default;
                foreach(var t in ts.touches)
                    if(t.press.isPressed){if(n==0)a=t.position.ReadValue();else if(n==1)b=t.position.ReadValue();n++;}
                if(n>1)
                {
                    pending=false;
                    float gap=Vector2.Distance(a,b);
                    if(!multi)
                    {
                        multi=true;distance=0;
                        if(n==2 && InScene(a) && InScene(b) && gap>1)
                        {
                            Pick((a+b)*.5f);
                            if(selected){distance=gap;initialSize=selected.transform.localScale.x;}
                            else lastResult="Önce bir nesneye dokun.";
                        }
                    }
                    if(n>2) distance=0;
                    if(selected && distance>0)
                    {
                        var tr=selected.transform;
                        float size=SizeRule.Pinch(initialSize,distance,gap);
                        tr.position+=tr.up*((size-tr.localScale.x)*.5f);
                        tr.localScale=Vector3.one*size;
                        lastResult=selected.name+"  /  "+Mathf.RoundToInt(size*100)+" cm";
                    }
                    return false;
                }
                if(multi){if(n==0)multi=false;return false;}
                var touch=ts.primaryTouch;
                if(touch.press.wasPressedThisFrame){pending=true;down=touch.startPosition.ReadValue();}
                if(touch.press.wasReleasedThisFrame)
                {
                    point=touch.position.ReadValue();
                    bool tap=pending && touch.phase.ReadValue()!=UnityEngine.InputSystem.TouchPhase.Canceled &&
                        Vector2.Distance(point,down)<Mathf.Min(Screen.width,Screen.height)*.045f;
                    pending=false;return tap;
                }
                if(n>0 || pending)return false;
            }
            var mouse=Mouse.current;
            if(mouse==null || !mouse.leftButton.wasPressedThisFrame)return false;
            point=mouse.position.ReadValue();return true;
        }
    }
}
