# EyeMouseAssist

Gerçek zamanlı yüz ve göz hareketlerini kullanarak bilgisayar fare kontrolü sağlayan, motor engelli bireylere yönelik yardımcı teknoloji sistemi.

## Proje Hakkında

EyeMouseAssist, standart bir USB web kamerası kullanarak kullanıcıların kafa ve göz hareketleriyle bilgisayar fare kontrolü gerçekleştirmesini sağlayan hibrit kontrollü bir yardımcı teknoloji uygulamasıdır.

Sistem; Python tabanlı MediaPipe görüntü işleme katmanı ile C#/.NET 8 WPF kontrol katmanını TCP soket mimarisi üzerinden haberleştirerek gerçek zamanlı ve düşük gecikmeli fare kontrolü sunmaktadır.

## Temel Özellikler

- Gerçek zamanlı yüz ve göz takibi
- MediaPipe FaceMesh ile 468 yüz landmark noktası işleme
- Hibrit kafa pozu + göz hareketi kontrol sistemi
- Düşük gecikmeli fare kontrolü
- Sol göz kırpma → Sol tıklama
- Sağ göz kırpma → Sağ tıklama
- Dinamik kalibrasyon desteği
- C# WPF kullanıcı arayüzü
- Python + ONNX Runtime entegrasyonu

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| Python | Görüntü işleme katmanı |
| MediaPipe FaceMesh | Yüz landmark tespiti |
| OpenCV | Kamera görüntü işleme |
| C# / .NET 8 | Kontrol sistemi |
| WPF | Masaüstü arayüz |
| TCP Socket | Katmanlar arası haberleşme |
| ONNX Runtime | Model çalışma altyapısı |

## Sistem Mimarisi

```text
Web Kamera
   ↓
Python + MediaPipe
   ↓
Yüz / Göz Analizi
   ↓
TCP Socket Haberleşmesi
   ↓
C# WPF Kontrol Katmanı
   ↓
Fare Hareketi ve Tıklama
```

## Performans

- Ortalama gecikme süresi: ~0.04 ms
- Ortalama kare hızı: 22–29 FPS
- Gerçek zamanlı kontrol desteği

## Akademik Çalışma

Bu proje, yardımcı teknolojiler ve insan-bilgisayar etkileşimi alanında akademik çalışma kapsamında geliştirilmiştir.

## Lisans

MIT License