using UnityEngine;
namespace G24
{
    public sealed partial class ARRaycastPlacement
    {
        ScenarioEngine lab=new ScenarioEngine();
        Texture2D labScreen;
        int lastScreen=-2;
        void LabTap(Vector2 p)
        {
            bool Hit(float x,float y,float w,float h)=>new Rect(x,y,w,h).Contains(p);
            if(Hit(12,6,146,54)){
                if(lab.Current<0)page=View.Home;else lab.Back();
                return;
            }
            if(lab.Current<0){
                for(int i=0;i<4;i++) if(Hit(20,211+99*i,350,88)){lab.Open(i);return;}
                if(Hit(20,636,350,56)){
                    if(lab.Completed==4){lab=new ScenarioEngine();return;}
                    for(int i=0;i<4;i++) if(!lab.Done[i]){lab.Open(i);break;}
                }
                return;
            }
            if(!lab.Passed){
                for(int i=0;i<3;i++)if(Hit(20,316+i*62,350,54)){lab.Answer(i);return;}
            }
            if(Hit(20,646,350,56)){
                if(!lab.Passed){lab.Open(lab.Current);return;}
                for(int i=1;i<4;i++){
                    int next=(lab.Current+i)%4;
                    if(!lab.Done[next]){lab.Open(next);return;}
                }
                lab.Back();
            }
        }

        void ShowLab(Rect canvas,float k)
        {
            int id=lab.Current;
            if(lastScreen!=id || !labScreen){
                labScreen=Resources.Load<Texture2D>("LabPage"+(id+1));
                lastScreen=id;
            }
            if(labScreen) DrawPage(canvas,k,labScreen);
            Rect Region(float x,float y,float w,float h)=>new Rect(canvas.x+x*k,canvas.y+LayoutY(y)*k,w*k,h*k);
            void Fill(float x,float y,float w,float h,Color c,float radius=12)=>
                GUI.DrawTexture(Region(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius*k);
            void Text(float x,float y,float w,float h,string value,int size,Color color,bool center=false,bool bold=false){
                label.fontSize=Mathf.RoundToInt(k*size);
                label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
                label.normal.textColor=color;
                label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
                GUI.Label(Region(x,y,w,h),value,label);
            }
            if(id<0){
                Text(264,138,104,28,lab.Completed+" / 4",17,mint,true,true);
                for(int i=0;i<4;i++){
                    Fill(21+88*i,180,82,6,lab.Done[i]?mint:tile,3);
                    if(lab.Done[i]){
                        Fill(277,237+99*i,83,35,new Color32(20,64,65,255));
                        Text(277,237+99*i,83,35,"Çözüldü",12,mint,true,true);
                    }
                }
                Fill(20,636,350,56,mint);
                Text(20,636,350,56,lab.Completed==4?"Laboratuvarı sıfırla":lab.Completed>0?"Devam et":"İlk senaryoyu başlat",17,backdrop,true,true);
                return;
            }
            bool pass=lab.Passed;
            int pick=lab.Choice;
            Color signal=pass?mint:pick<0?dim:coral;
            if(pick>=0) Fill(20,316+pick*62,6,54,signal,3);
            Fill(20,511,350,118,pass?new Color32(15,53,57,255):tile);
            string title=pass?ScenarioEngine.Evidence[id]:pick<0?"İlk ölçüm":"Sorun sürüyor";
            string message=pass?ScenarioEngine.Why[id]:pick<0?LabAdvice.Titles[(int)lab.Before]+". Bir çözüm seç ve sonucu kontrol et.":ScenarioEngine.Hints[id*3+pick]+" Başka bir seçenek dene.";
            Text(35,519,320,30,title,15,signal,false,true);
            Text(35,550,320,70,message,14,Color.white);
            Fill(20,646,350,56,pass?mint:tile);
            Text(20,646,350,56,pass?(lab.Completed==4?"Sonuçları gör":"Sıradaki senaryo"):"Senaryoyu yeniden başlat",16,pass?backdrop:Color.white,true,true);
        }
    }
}
