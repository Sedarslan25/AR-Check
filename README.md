<img src="Assets/G24/G24Icon.png" width="92" alt="AR Check simgesi">

# AR Check

**Android için artırılmış gerçeklik test ve hata ayıklama uygulaması**

Kamerada masayı görmek, telefonun masayı yerleştirme yüzeyi olarak tanıdığı anlamına gelmez. AR Check, bir nesne ekrana dokununca görünmediğinde sorunun hangi aşamada oluştuğunu incelemeye yardımcı olur.

## Demo videoları

### Android telefon kaydı · 1 dk 27 sn

Gerçek bir yüzeye renkli nesneler yerleştirme, oturum sonuçlarını inceleme ve hata senaryolarını deneme.

https://github.com/user-attachments/assets/ae932c81-6003-448b-a283-8d3ad42903ba

### Unity Play Mode · 1 dk 12 sn

Unity’nin Game penceresinde dört hata senaryosu ve yüzey bulunamadığında gösterilen uyarı.

https://github.com/user-attachments/assets/d8e63219-5c68-474d-8f6e-94c81e87df3e

[Telefon kaydını indir](https://raw.githubusercontent.com/Sedarslan25/AR-Check/main/Videolar/AR-Check-Uygulama-Demosu.mp4) · [Unity kaydını indir](https://raw.githubusercontent.com/Sedarslan25/AR-Check/main/Videolar/AR-Check-Unity-PlayMode.mp4)

## Uygulamada neler var?

- **AR deneyimi** — Küp, küre, piramit veya silindir seçin. Rengi değiştirin ve iki parmakla boyutu ayarlayın.
- **Tanı paneli** — Yüzey sayısını, dokunma ve yerleştirme sonuçlarını izleyin. Kural tabanlı önerilerle sorunun kaynağını araştırın.
- **Oturum analizi** — Yerleştirme oranını, nesne dağılımını, ilk yüzeyin algılanma süresini ve FPS değerini inceleyin.
- **Hata laboratuvarı** — Kamera izni, yüzey taraması, geçersiz konum ve takip kaybı senaryolarını gerçek oturum sayaçlarını etkilemeden deneyin.

## AR entegrasyonu

Unity AR Foundation 6.3.1, Android’de ARCore XR Plugin 6.3.1 ile çalışır. AR Session cihaz takibini yönetir. XR Origin, takip verisini Unity sahnesinin koordinatlarına taşır.

1. AR Plane Manager algılanan yüzeyleri takip eder.
2. [ARRaycastPlacement](Assets/G24/Scripts/ARRaycastPlacement.cs), dokunulan ekran noktasından bir ışın gönderir. PlaneWithinPolygon filtresi, isabetin algılanan yüzeyin sınırları içinde kalmasını sağlar.
3. [PlacementValidator](Assets/G24/Scripts/PlacementValidator.cs) konumun üç bileşeninin de sonlu olduğunu doğrular. Başlangıç noktasının altındaki bir masa için negatif Y değeri geçerli olabilir.
4. Geçerli isabette nesne yerleştirilir. İsabet yoksa tanı kayıtları sorunu incelemeye yardımcı olur.

## Projeyi çalıştırma

1. Unity Hub üzerinden Unity **6000.3.29f1** ve Android Build Support modülünü SDK, NDK ve OpenJDK ile kurun.
2. Depoyu klonlayın. Unity Hub üzerinden Assets, Packages ve ProjectSettings klasörlerini içeren kök dizini açın.
3. Paketler yüklendikten sonra [G24_AR_Demo sahnesini](Assets/Scenes/G24_AR_Demo.unity) açın.
4. Android için **G24 → Build Android ARCore Fix APK** komutunu kullanın. APK’yı ARCore destekli bir telefona kurup kamera izni verin.

## Test ve hata ayıklama

Unity’de **Window → General → Test Runner → EditMode → Run All** yoluyla [testleri](Assets/G24/Tests/EditMode) çalıştırın.

Telefon üzerinde önce yüzey algılanmadan ekrana dokunun. Ardından aydınlık ve desenli bir masayı yavaşça tarayın ve algılanan alanın ortasına dokunun. İki denemenin sonuçlarını tanı geçmişinde karşılaştırın. Android Logcat kayıtlarında G24_AR etiketini arayın.

EditMode testleri uygulama kurallarını sınar. Kamera ve yüzey takibinin gerçek ortamdaki davranışını ayrıca telefonda kontrol edin.

**G24** · Artırılmış gerçeklikte hata ayıklama ve test
