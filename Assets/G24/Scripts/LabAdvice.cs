namespace G24
{
    public enum LabIssue { None, Unsupported, Permission, Configuration, Frames, Light, Motion, Features, Tracking, Surface, Miss, Position }

    public static class LabAdvice
    {
        public static LabIssue Evaluate(bool unsupported, bool permission, bool configured,
            bool live, bool tracking, string reason, int planes, float seconds, LabIssue attempt)
        {
            if (unsupported) return LabIssue.Unsupported;
            if (!permission) return LabIssue.Permission;
            if (!configured) return LabIssue.Configuration;
            if (seconds < 3 && attempt == LabIssue.None) return LabIssue.None;
            if (!live) return LabIssue.Frames;
            if (!tracking)
            {
                switch (reason)
                {
                    case "InsufficientLight": return LabIssue.Light;
                    case "ExcessiveMotion": return LabIssue.Motion;
                    case "InsufficientFeatures": return LabIssue.Features;
                    default: return LabIssue.Tracking;
                }
            }
            if (attempt == LabIssue.Position) return attempt;
            if (planes == 0 && (seconds >= 8 || attempt == LabIssue.Miss)) return LabIssue.Surface;
            return attempt;
        }
        public static readonly string[] Titles = { "", "AR desteği bulunamadı", "Kamera izni kapalı",
            "Sahne bağlantısı eksik", "Kamera karesi gelmiyor", "Işık yetersiz", "Hareket çok hızlı",
            "Görsel ayrıntı yetersiz", "Konum takibi bekleniyor", "Yüzey algılanamadı",
            "Dokunma yüzeye denk gelmedi", "Geçersiz konum" };
        public static readonly string[] Tips = { "", "ARCore destekli bir cihazda tekrar dene.",
            "Ayarlar > Uygulamalar > AR Check > İzinler bölümünden kameraya izin ver.",
            "Unity sahnesinde kamera, yüzey, ışın ve küp bağlantılarını kontrol et.",
            "Kamerayı kullanan diğer uygulamaları kapat. Gerekirse uygulamayı yeniden aç.",
            "Daha aydınlık bir alana geç. Kamerayı doğrudan ışığa tutma.",
            "Telefonu bir an sabit tut, sonra yavaşça hareket ettir.",
            "Kamerayı desenli bir yüzeye yönelt. Düz, parlak alanlardan kaçın.",
            "Telefonu sabit tut. Ardından daha önce taradığın bölgeye geri dön.",
            "Aydınlık, desenli bir masayı iki farklı açıdan yavaşça tara.",
            "Taranan masanın kenarı yerine ortasına dokun.",
            "Nesne eklenmedi. Yüzeyi yeniden tara ve başka bir noktaya dokun." };
    }
}
