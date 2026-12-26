using UnityEngine;

namespace G24
{
    // All measurements are synthetic. Never call ARSession, permissions or live counters here.
    public sealed class ScenarioEngine
    {
        public int Current {get;private set;} = -1;
        public int Choice {get;private set;} = -1;
        public int Completed {get;private set;}
        public bool Passed {get;private set;}
        public readonly bool[] Done=new bool[4];
        public LabIssue Before {get;private set;}
        public LabIssue After {get;private set;}
        public static readonly string[] Evidence={
            "İzin açık  /  Kare akışı başladı",
            "1 yüzey  /  İsabet var",
            "Y = −0,42 m  /  Konum geçerli",
            "Takip aktif  /  Hareket normal"
        };
        public static readonly string[] Why={
            "Kamera izni olmadan görüntü alınamaz. İzin verilince örnek akış yeniden başladı.",
            "Desenli yüzey ve farklı açılar takibi kolaylaştırdı. Yeni ışın yüzeye ulaştı.",
            "Yeni ölçüm sonlu. Y değerinin negatif olması tek başına hata değildir.",
            "Telefon sabitlenince aşırı hareket uyarısı kalktı ve takip yeniden başladı."
        };
        public static readonly string[] Hints={
            "Işık düzeyi kamera iznini değiştirmez.","","Yeni bir tarama izin sorununu çözmez.",
            "","Görüntü zaten geliyor. Yüzey sayısına bak.","Nesne boyutu yüzey algılamayı etkilemez.",
            "Geçersiz ölçümü kabul etmek nesneyi yanlış yere taşıyabilir.","Birimi değiştirmek NaN değerini düzeltmez.","",
            "Hızlı hareket görüntü takibini zorlaştırır.","","Nesne rengi cihazın takibini etkilemez."
        };
        public void Open(int id)
        {
            if(id<0 || id>=4)return;
            Current=id; Choice=-1; Passed=false;
            Before=After=Probe(id,-1);
        }
        public void Back(){Current=-1;Choice=-1;Passed=false;}
        public void Answer(int option)
        {
            if(Current<0 || option<0 || option>2 || Passed)return;
            Choice=option;
            After=Probe(Current,option);
            Passed=Before!=LabIssue.None && After==LabIssue.None;
            if(Passed && !Done[Current]){Done[Current]=true;Completed++;}
        }
        static LabIssue Probe(int id,int action)
        {
            bool allowed=id!=0 || action==1;
            int planes=id==1 && action!=0 ? 0 : 1;
            bool stable=id!=3 || action==1;
            float y=id==2 && action!=2 ? float.NaN : -.42f;
            var attempt=!PlacementValidator.IsFiniteHit(new Vector3(.1f,y,.2f)) ? LabIssue.Position :
                planes==0 ? LabIssue.Miss : LabIssue.None;
            return LabAdvice.Evaluate(false,allowed,true,allowed,stable,stable?"":"ExcessiveMotion",planes,10,attempt);
        }
    }
}
