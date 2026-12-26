using UnityEngine;
namespace G24
{
    public sealed partial class ARRaycastPlacement
    {
        Texture2D orbit;
        GameObject placed;
        float birth;
        void Spin(Rect canvas,float u)
        {
            if(!orbit) orbit=Resources.Load<Texture2D>("Orbit");
            if(!orbit)return;
            float t=Time.unscaledTime;
            int frame=(int)(t*24)%64;
            float y=286+6*Mathf.Sin(t*2);
            Rect area=new Rect(canvas.x+121*u,canvas.y+LayoutY(y-74)*u,148*u,148*u);
            GUI.DrawTextureWithTexCoords(area,orbit,new Rect((frame%8)/8f,(7-frame/8)/8f,.125f,.125f));
        }
        void Celebrate(GameObject obj)
        {
            placed=obj;birth=Time.unscaledTime;
#if UNITY_ANDROID && !UNITY_EDITOR
            try{
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity")){
                    activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{
                        try{
                            using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                            using(var app=player.GetStatic<AndroidJavaObject>("currentActivity"))
                            using(var window=app.Call<AndroidJavaObject>("getWindow"))
                            using(var view=window.Call<AndroidJavaObject>("getDecorView"))
                                view.Call<bool>("performHapticFeedback",1);
                        }catch(AndroidJavaException){}
                    }));
                }
            }catch(AndroidJavaException){}
#endif
        }
        void CameraEffects(Rect head,Rect foot,float u,int planes,bool live)
        {
            float now=Time.unscaledTime;
            float top=head.yMax+12*u, bottom=(issue!=LabIssue.None&&!details?Hint(foot,u).y:foot.y)-12*u;
            float span=bottom-top;
            if(span<80*u || details)return;
            if(planes==0 && live){
                float width=Mathf.Min(233*u,span*1.2f);
                float y=top+span*(.5f+.36f*Mathf.Sin(now*2.3f));
                for(int i=3;i>=0;i--){
                    var c=mint;c.a=i==0?.92f:.09f;
                    float h=(2+5*i)*u;
                    GUI.DrawTexture(new Rect(head.center.x-width/2,y-h/2,width,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,h/2);
                }
            }
            float p=(now-birth)/.68f;
            if(!placed || p<0 || p>=1 || !Camera.main)return;
            Vector3 screen=Camera.main.WorldToScreenPoint(placed.transform.position);
            if(screen.z<=0)return;
            float radius=u*(15+80*p*(2-p));
            var color=mint;color.a=1-p;
            GUI.DrawTexture(new Rect(screen.x-radius,Screen.height-screen.y-radius,2*radius,2*radius),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,3*u,radius);
        }
    }
}
