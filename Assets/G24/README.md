# G24 teknik notları

[Kurulum, AR entegrasyonu ve test adımları](../../README.md)

G24_AR_Demo sahnesinde AR Session, XR Origin, AR Plane Manager ve AR Raycast Manager birlikte çalışır.

Canlı yerleştirme akışında ARRaycastPlacement, yüzeye isabet eden konumu PlacementValidator.IsFiniteHit ile sınar. NaN ve sonsuz değerler reddedilir. Yükseklik için alt sınır kullanan IsValidPlacement ve ClampToFloor ayrı yardımcı yöntemlerdir.

Logcat içinde G24_AR etiketiyle kayıtları filtreleyin. No tracked plane hit uyarısı alırsanız yüzey sayısını kontrol edin. Sayı sıfırsa kamerayı yavaşça hareket ettirin. Yüzey algılandıysa sınırların içinde bir noktaya dokunun.
