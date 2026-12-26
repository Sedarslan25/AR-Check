using UnityEngine;
using System.Collections.Generic;
namespace G24
{
    public sealed partial class ARRaycastPlacement
    {
        SessionStats stats=new SessionStats();
        readonly List<string> history=new List<string>();
        readonly Texture2D[] rings=new Texture2D[2];
        readonly Color32[] reportColors={new Color32(77,241,201,255),new Color32(102,166,255,255),new Color32(192,148,255,255),new Color32(255,196,96,255)};
        readonly Color32 coral=new Color32(255,129,143,255);
        bool dirty=true;
        bool paused;
        int historyPage;
        void OnApplicationPause(bool value){paused=value;stats.Pause();}
        void Note(string title)
        {
            history.Insert(0, SessionStats.Clock(stats.Seconds)+"    "+title);
            if(history.Count>30)history.RemoveAt(30);
            historyPage=0;
        }
        void MakeRing(int index,int[] counts,int total,Color32[] palette)
        {
            const int n=288;
            var tex=rings[index];
            if(!tex) tex=rings[index]=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++){
                float dx=x-143.5f,dy=y-143.5f;
                float r=Mathf.Sqrt(dx*dx+dy*dy);
                if(r<108 || r>142) continue;
                float angle=Mathf.Atan2(dx,dy)/(Mathf.PI*2);
                if(angle<0)angle++;
                int segment=SessionStats.Segment(angle,counts,total);
                var color=segment<0 ? new Color32(51,72,98,255) : palette[segment];
                color.a=(byte)(255*Mathf.Clamp01(Mathf.Min(r-108,142-r)));
                pixels[y*n+x]=color;
            }
            tex.SetPixels32(pixels);tex.Apply();
        }
        void UpdateRings()
        {
            if(!dirty && rings[0] && rings[1])return;
            MakeRing(0,new[]{placementCount,tapCount-placementCount},tapCount,new[]{reportColors[0],coral});
            MakeRing(1,stats.Counts,placementCount,reportColors);
            dirty=false;
        }
    }
}
