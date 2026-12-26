namespace G24
{
    public sealed class SessionStats
    {
        public float Seconds {get; private set;}
        public float First {get; private set;} = -1;
        public int Fps {get; private set;}
        public readonly int[] Counts = new int[4];
        int frames;
        float window;
        public void Tick(float dt,bool hasPlane)
        {
            if(dt<=0 || float.IsInfinity(dt) || float.IsNaN(dt)) return;
            Seconds+=dt;
            if(hasPlane && First<0) First=Seconds;
            window+=dt;
            frames++;
            if(window>=1){
                Fps=(int)(frames/window+.5f);
                Pause();
            }
        }
        public void Pause(){window=0;frames=0;}
        public static string Clock(float time) => ((int)time/60).ToString("00")+":"+((int)time%60).ToString("00");
        public static string Rate(int hits,int taps) => taps==0 ? "—" : "%"+(int)(100.0*hits/taps+.5);
        public static int Segment(float fraction,int[] counts,int total)
        {
            if(total<=0) return -1;
            float offset=fraction*total;
            for(int i=0;i<counts.Length;i++){offset-=counts[i]; if(offset<0)return i;}
            return -1;
        }
    }
}
