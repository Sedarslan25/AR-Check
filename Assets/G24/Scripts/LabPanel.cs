using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

namespace G24
{
    public sealed partial class ARRaycastPlacement
    {
        readonly List<GameObject> markers = new List<GameObject>();
        readonly List<string> events = new List<string>();
        ARCameraFrameDiagnostics frames;
        bool details;
        LabIssue issue, attempt;
        float started, nextCheck;
        void Retry()
        {
            issue = attempt = LabIssue.None;
            started = Time.realtimeSinceStartup;
            nextCheck = started + .4f;
            lastResult = "Yüzeyi yavaşça tara ve yerleştirmek için dokun.";
        }
        void CheckSignals()
        {
            float now = Time.realtimeSinceStartup;
            if (now < nextCheck) return;
            nextCheck = now + .25f;
            bool permission = true;
#if UNITY_ANDROID && !UNITY_EDITOR
            permission = UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera);
#endif
            int count = planeManager ? planeManager.trackables.count : 0;
            var state = ARSession.state;
            var result = LabAdvice.Evaluate(state == ARSessionState.Unsupported, permission,
                frames && planeManager && raycastManager && placementPrefab, frames && frames.Live,
                state == ARSessionState.SessionTracking, ARSession.notTrackingReason.ToString(),
                count, now-started, attempt);
            if (issue == LabIssue.Surface && count > 0 && result == LabIssue.Miss)
                result = attempt = LabIssue.None;
            if (result == issue) return;
            issue = result;
            if(issue!=LabIssue.None) Note(LabAdvice.Titles[(int)issue]);
            if (issue != LabIssue.None)
                Debug.LogWarning("[G24_AR] " + LabAdvice.Titles[(int)issue]);
            else if (attempt == LabIssue.None && !lastResult.Contains("yerleştirildi"))
                lastResult = count > 0 ? "Yüzey bulundu. Yerleştirmek için dokun." : "Yüzeyi yavaşça tara.";
        }
        Rect Hint(Rect foot, float u) => new Rect(foot.x,foot.y-106*u,foot.width,98*u);
        enum View { Home, Camera, Report, Lab }
        View page;
        Texture2D home;
        static readonly Color backdrop = new Color32(9,18,34,255);
        // Immersive mode may report a full safe area even when navigation buttons overlay the app.
        static Rect ControlArea()
        {
            Rect safe=Screen.safeArea;
            float shortSide=Mathf.Min(Screen.width,Screen.height);
            float unit=shortSide/390f;
            float bottom=Mathf.Max(safe.yMin,58f*unit);
            float top=Mathf.Max(Screen.height-safe.yMax,29f*unit);
            float left=safe.xMin,right=safe.xMax;
            if(Screen.width>Screen.height){
                left=Mathf.Max(left,58f*unit);
                right=Mathf.Min(right,Screen.width-58f*unit);
            }
            return Rect.MinMaxRect(left,bottom,right,Mathf.Max(bottom,Screen.height-top));
        }
        Rect Canvas(out float scale)
        {
            Rect a = ControlArea();
            // Home artwork starts at 20 and ends 13 units above the bottom.
            // Balance its visible margins while keeping the navigation inset fixed.
            if(page==View.Home && Screen.height>Screen.width)
            {
                float top=Mathf.Max(Screen.height-a.yMax,51f*a.width/390f);
                a.yMax=Mathf.Max(a.yMin,Screen.height-top);
            }
            scale = Mathf.Min(a.width/390f,a.height/760f);
            // Center the visible content, accounting for the blank artwork below the last control.
            if(Screen.height>Screen.width && (page==View.Lab || page==View.Report) && scale>0)
            {
                float first=page==View.Lab ? 17f : 15f;
                float last=page==View.Lab ? 736f : 718f;
                float minY=Screen.height-a.yMax;
                float maxY=Screen.height-a.yMin-last*scale;
                float y=Mathf.Clamp((Screen.height-(first+last)*scale)*.5f,minY,maxY);
                extraHeight=0;
                return new Rect(a.center.x-195*scale,y,390*scale,760*scale);
            }
            extraHeight=scale>0?Mathf.Max(0,a.height/scale-760):0;
            return new Rect(a.center.x-195*scale,Screen.height-a.yMax,390*scale,a.height);
        }
        float extraHeight;
        static readonly int[] homeGaps={183,451,529};
        static readonly int[] reportGaps={108,362,453,589,657};
        static readonly int[] labGaps={62,199,304,403,502,609,624,700};
        static readonly int[] caseGaps={62,149,267,310,374,436,505,638,710};
        int[] Breaks => page==View.Home?homeGaps:page==View.Report?reportGaps:lab.Current<0?labGaps:caseGaps;
        float LayoutY(float y)
        {
            var gaps=Breaks;
            int n=0;
            while(n<gaps.Length && y>=gaps[n])n++;
            return y+extraHeight*n/gaps.Length;
        }
        float TouchY(float y)
        {
            var gaps=Breaks;
            for(int i=gaps.Length-1;i>=0;i--){
                float begin=gaps[i]+extraHeight*i/gaps.Length;
                if(y>=begin+extraHeight/gaps.Length)return y-extraHeight*(i+1)/gaps.Length;
                if(y>=begin)return -1;
            }
            return y;
        }
        void DrawPage(Rect canvas,float k,Texture2D texture)
        {
            // Use the page's own solid corner, with identical texture and color conversion.
            GUI.DrawTextureWithTexCoords(new Rect(0,0,Screen.width,Screen.height),
                texture,new Rect(.005f,.992f,.002f,.002f),false);
            var gaps=Breaks;
            for(int i=0;i<=gaps.Length;i++){
                float start=i==0?0:gaps[i-1];
                float end=i==gaps.Length?760:gaps[i];
                var dst=new Rect(canvas.x,canvas.y+LayoutY(start)*k,canvas.width,(end-start)*k);
                GUI.DrawTextureWithTexCoords(dst,texture,new Rect(0,1-end/760f,1,(end-start)/760f),false);
            }
        }
        GUIStyle label;
        static readonly Color ink = new Color(.035f,.07f,.13f,.94f);
        static readonly Color tile = new Color(.105f,.16f,.24f);
        static readonly Color mint = new Color(.29f,.94f,.76f);
        static readonly Color dim = new Color(.74f,.81f,.9f);
        static readonly Color amber = new Color(1,.76f,.38f);
        void OnEnable() => Application.logMessageReceived += Record;
        void OnDisable() => Application.logMessageReceived -= Record;
        void Record(string message, string stack, LogType type)
        {
            if (!message.StartsWith("[G24_AR]")) return;
            events.Insert(0,System.DateTime.Now.ToString("HH:mm:ss  ") + message.Substring(8).Trim());
            if (events.Count > 3) events.RemoveAt(3);
        }

        void LayoutPanel(out Rect head, out Rect foot, out float unit)
        {
            Rect a = ControlArea();
            unit = Mathf.Min(a.width / 390f, a.height / 530f);
            float width = Mathf.Min(a.width - 24*unit, 490*unit);
            float left = a.center.x - width/2;
            float headerY=Screen.height-a.yMax+10*unit;
            if(Screen.height>Screen.width)
                headerY=Mathf.Min(headerY+Mathf.Max(0,a.height-530*unit),
                    Mathf.Max(headerY,a.yMin+12*unit));
            head = new Rect(left,headerY,width,94*unit);
            float h = (details ? 310 : 214)*unit;
            foot = new Rect(left, Screen.height-a.yMin-h-12*unit,width,h);
        }

        bool HandlePanel(Vector2 pos)
        {
            LayoutPanel(out var head,out var foot,out float u);
            pos.y = Screen.height-pos.y;
            if (!ControlArea().Contains(new Vector2(pos.x,Screen.height-pos.y))) return true;
            if (page != View.Camera)
            {
                Rect canvas = Canvas(out float k);
                if (k <= 0) return true;
                Vector2 point = (pos-canvas.position)/k;
                point.y=TouchY(point.y);
                if(page==View.Lab){LabTap(point);return true;}
                if(page==View.Home && new Rect(24,693,342,54).Contains(point)){page=View.Lab;lab.Back();return true;}
                if(page==View.Report && new Rect(193,456,177,40).Contains(point)){
                    if(point.x<248 && historyPage>0) historyPage--;
                    if(point.x>=308 && (historyPage+1)*3<history.Count) historyPage++;
                    return true;
                }
                if ((page==View.Report ? new Rect(20,596,350,54) : new Rect(24,544,342,61)).Contains(point)) { page = View.Camera; Retry(); }
                else if ((page==View.Report ? new Rect(20,664,350,54) : new Rect(24,619,342,61)).Contains(point))
                    page = page == View.Report ? View.Home : View.Report;
                return true;
            }
            if (head.Contains(pos))
            {
                if (pos.y < head.y + 42*u)
                    page = pos.x < head.center.x ? View.Home : View.Report;
                return true;
            }
            if (issue != LabIssue.None && !details && Hint(foot,u).Contains(pos))
            {
                if (pos.x >= foot.xMax-112*u && pos.y < foot.y-65*u) Retry();
                return true;
            }
            if (!foot.Contains(pos)) return false;
            if (!details && Toolbar(pos,foot,u)) return true;
            if (pos.y >= foot.yMax-54*u && pos.y <= foot.yMax-10*u)
            {
                if (pos.x >= foot.x+10*u && pos.x < foot.center.x-4*u) details = !details;
                if (pos.x >= foot.center.x+4*u && pos.x < foot.xMax-10*u)
                {
                    foreach(var obj in markers) if(obj) Destroy(obj);
                    markers.Clear();
                    selected=null;
                    Retry();
                    tapCount = placementCount = 0;
                    stats=new SessionStats(); dirty=true; history.Clear(); historyPage=0;
                    events.Clear();
                    lastResult = "Nesneler temizlendi. Yeni deneme için yüzeye dokun.";
                    Debug.Log("[G24_AR] Sayaçlar sıfırlandı.");
                }
            }
            return true;
        }

        void OnGUI()
        {
            if(Event.current.type != EventType.Repaint) return;
            LayoutPanel(out var head,out var foot,out float u);
            if(u <= 0) return;
            if(label == null) label = new GUIStyle(GUI.skin.label) {
                padding = new RectOffset(), wordWrap = true, richText = false,
                clipping = TextClipping.Clip
            };
            void Box(Rect r,Color c) => GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,12*u);
            void Line(Rect r,float x,float y,float w,float h,string s,int size,Color color,bool bold=false,bool center=false)
            {
                label.fontSize = Mathf.RoundToInt(size*u);
                label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
                label.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
                label.normal.textColor = color;
                GUI.Label(new Rect(r.x+x*u,r.y+y*u,w*u,h*u),s,label);
            }
            if(page != View.Camera)
            {
                Rect canvas = Canvas(out u);
                GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture,ScaleMode.StretchToFill,false,0,QualitySettings.activeColorSpace==ColorSpace.Linear ? backdrop.linear : backdrop,0,0);
                if(page==View.Lab){ShowLab(canvas,u);return;}
                if(page == View.Home)
                {
                    if(!home) home = Resources.Load<Texture2D>("G24Home");
                    if(home) DrawPage(canvas,u,home);
                    Spin(canvas,u);
                    return;
                }
                UpdateRings();
                Rect R(float x,float y,float w,float h)=>new Rect(canvas.x+x*u,canvas.y+LayoutY(y)*u,w*u,h*u);
                void T(float x,float y,float w,float h,string text,int size,Color c,bool bold=false,bool center=false)
                    =>Line(canvas,x,LayoutY(y),w,h,text,size,c,bold,center);
                T(22,8,346,26,"AR CHECK    /    G24",12,mint,true);
                T(22,34,346,44,"Oturum analizi",30,Color.white,true);
                T(22,79,346,23,"Son sıfırlamadan bu yana",14,dim);
                for(int j=0;j<2;j++){
                    float x=20+181*j;
                    Box(R(x,116,169,239),tile);
                    T(x,123,169,28,j==0?"Yerleştirme":"Nesne dağılımı",15,Color.white,true,true);
                    GUI.DrawTexture(R(x+26.5f,157,116,116),rings[j]);
                    T(x,188,169,35,j==0?SessionStats.Rate(placementCount,tapCount):placementCount.ToString(),23,Color.white,true,true);
                    T(x,220,169,19,j==0?tapCount+" deneme":"nesne",11,dim,false,true);
                }
                void Key(float x,float y,Color c,string text)
                {
                    Box(R(x,y+6,9,9),c);
                    T(x+14,y,130,21,text,12,Color.white);
                }
                Key(36,288,mint,"Yerleşti   "+placementCount);
                Key(36,314,coral,"Yerleşmedi   "+(tapCount-placementCount));
                for(int i=0;i<4;i++) Key(211+79*(i%2),288+26*(i/2),reportColors[i],shapes[i]+" "+stats.Counts[i]);
                Box(R(20,369,350,78),tile);
                for(int i=0;i<3;i++){
                    float x=21+116*i;
                    string value=i==0 ? SessionStats.Clock(stats.Seconds) : i==1 ? (stats.First<0?"—":stats.First.ToString("0.0",System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))+" sn") : (stats.Fps==0?"—":stats.Fps.ToString());
                    T(x,378,116,30,value,19,i==1?reportColors[1]:mint,true,true);
                    T(x,408,116,25,i==0?"AR süresi":i==1?"İlk yüzey":"Son FPS",13,dim,false,true);
                }
                T(22,459,180,34,"Tanı geçmişi",17,Color.white,true);
                int pages=(history.Count+2)/3;
                if(pages>1){
                    T(193,456,55,40,"<",19,historyPage>0?mint:dim,true,true);
                    T(248,456,60,40,(historyPage+1)+" / "+pages,13,dim,false,true);
                    T(308,456,62,40,">",19,historyPage+1<pages?mint:dim,true,true);
                }
                if(history.Count==0) T(22,496,345,58,tapCount==0?"AR ekranında bir yüzeye dokunarak ilk denemeni yap.":"Bu oturumda tanı uyarısı kaydedilmedi.",14,dim);
                for(int i=0;i<3 && i+historyPage*3<history.Count;i++)
                    T(23,497+i*27,344,26,history[i+historyPage*3],13,dim);
                Box(R(20,596,350,54),mint);
                T(20,596,350,54,"AR deneyimine geç",17,backdrop,true,true);
                Box(R(20,664,350,54),tile);
                T(20,664,350,54,"Ana sayfa",17,Color.white,true,true);
                return;
            }

            float width = head.width/u;
            bool tracking = ARSession.state == ARSessionState.SessionTracking;
            int planes = planeManager ? planeManager.trackables.count : 0;
            bool live = frames && frames.Live;
            CameraEffects(head,foot,u,planes,live);
            Box(head,ink);
            Line(head,10,5,96,36,"< Ana sayfa",14,mint,true,true);
            Line(head,width-105,5,96,36,"Sonuçlar >",14,mint,true,true);
            Line(head,width/2-62,5,124,36,tracking ? "TAKİP AKTİF" : "BEKLENİYOR",12,tracking ? mint : amber,true,true);
            string[] titles = {"YÜZEY","DOKUNMA","YERLEŞEN"};
            int[] counts = {planes,tapCount,placementCount};
            for(int i=0;i<3;i++){
                float col = width/3;
                Line(head,col*i,42,col,17,titles[i],11,dim,true,true);
                Line(head,col*i,58,col,29,counts[i].ToString(),21,i==2 ? mint : Color.white,true,true);
            }
            if (!details && issue != LabIssue.None)
            {
                Rect h = Hint(foot,u);
                Box(h,ink);
                Line(h,14,6,width-126,32,LabAdvice.Titles[(int)issue],14,amber,true);
                Box(new Rect(h.xMax-108*u,h.y+5*u,100*u,34*u),tile);
                Line(h,width-108,5,100,34,"Tekrar dene",13,mint,true,true);
                Line(h,14,39,width-28,54,LabAdvice.Tips[(int)issue],14,Color.white);
            }
            Box(foot,ink);
            Line(foot,16,5,width-32,52,lastResult,15,Color.white,true);
            if(details){
                string permission = "cihazda kontrol edilir";
#if UNITY_ANDROID && !UNITY_EDITOR
                permission = UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera) ? "verildi" : "verilmedi";
#endif
                Line(foot,16,58,width-32,22,"Kamera izni • "+permission,14,dim);
                Line(foot,16,81,width-32,22,(live ? "Akış canlı" : "Kare bekleniyor")+"  /  "+(frames ? frames.FrameCount : 0)+" kare",14,live ? mint : amber,true);
                Line(foot,16,104,width-32,24,ARSession.state+" / "+ARSession.notTrackingReason,13,dim);
                Line(foot,16,134,width-32,20,"SON KAYITLAR",11,mint,true);
                for(int i=0;i<events.Count;i++){
                    string msg=events[i];
                    Line(foot,16,155+30*i,width-32,29,msg.Length>74 ? msg.Substring(0,71)+"..." : msg,12,Color.white);
                }
            }
            if(!details){
                float cell=(width-20)/4;
                for(int i=0;i<4;i++){
                    Rect chip=new Rect(foot.x+(12+i*cell)*u,foot.y+56*u,(cell-4)*u,46*u);
                    Box(chip,i==shape?mint:tile);
                    if(!icons[i]) icons[i]=Resources.Load<Texture2D>("Shape"+i);
                    if(icons[i]) GUI.DrawTexture(new Rect(chip.center.x-11*u,chip.y+3*u,22*u,22*u),icons[i]);
                    Line(chip,0,24,cell-4,20,shapes[i],12,i==shape?backdrop:Color.white,true,true);
                }
                for(int i=0;i<colors.Length;i++){
                    float x=foot.x+(10+(i+.5f)*(width-20)/colors.Length)*u;
                    void Dot(float radius,Color c) => GUI.DrawTexture(new Rect(x-radius*u,foot.y+(127-radius)*u,2*radius*u,2*radius*u),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius*u);
                    if(i==paint){ Dot(18,Color.white); Dot(16,ink); }
                    Dot(13,colors[i]);
                }
            }
            for(int i=0;i<2;i++){
                Rect b = new Rect(i==0 ? foot.x+10*u : foot.center.x+4*u,foot.yMax-54*u,foot.width/2-14*u,44*u);
                Box(b,i==0 ? mint : tile);
                Line(b,0,0,b.width/u,44,i==0 ? (details ? "Paneli kapat" : "Tanı paneli") : "Sıfırla",15,i==0 ? ink : Color.white,true,true);
            }
        }
    }
}
