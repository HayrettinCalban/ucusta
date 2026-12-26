# Vora Sena Sedan · Modelleme talimatları

## Tasarım

- Üçler Oto'daki beyaz dört kapılı Vora Sena sedanı ve 34 SNA 13 plakasını görsel başlangıç noktası al. Mevcut otomobilin geometrisini içe aktarma. Kaportayı kesitlerden yeniden çiz.
- Metreyle çalış. Yaklaşık 4,54 m boy, 1,80 m gövde genişliği ve 2,64 m aks aralığı hedefle. Zemini Z = 0, aracın önünü −Y, simetri düzlemini X = 0 olarak ayarla. Ölçüler görsel model içindir.
- Tekerlek yuvalarını gerçekten aç. Çamurluğu omuz çizgisiyle birleştir. Kapı, bagaj ve kaput aralıklarını belirgin tut. Camların arkasında döşemeyi, koltukları ve direksiyonu modelle.
- Farları, krom çerçeveli ızgarayı, jantları ve stopları ayrı katmanlarla işle. Boya, kauçuk, cam ve metal için düzenlenebilir malzemeler kullan.

## Kaput ve boş hacim

1. Kaputu gövdeden bağımsız bir dış sac ve iç çerçeve olarak yap. Bütün hareketli parçaları ön cam dibindeki tek bir X eksenine bağla.
2. İlk karede kaputu kaldır. 60. karede kaput çizgisini çamurluklarla hizala. Hareket sırasında camla kesişme olup olmadığını kontrol et.
3. Motor yuvasını önde travers, arkada yangın duvarı, iki yanda iç çamurluk ve altta sac tabanla sınırla. Merkeze motor, kablo, hortum, oyun nesnesi veya dolgu koyma. Kapağın altına da ekipman yerleştirme.
4. Merkezi boşluğu üstten ve içinden ışınlarla ölç. Açık ve kapalı durumu, arka görünüşü ve bölmeyi yakından görüntüle. Kaydedilen dosyayı yeniden açıp denetle.

## Teslim

Düzenlenebilir modeli ve üretim betiğini bu klasörde, görselleri Gorseller/Egea altında sakla. Eski garajı, oyun kaynaklarını ve paketleri olduğu gibi bırak.

## Blender'da kullanım

- Egea.blend dosyasını aç. Başlangıç görünümünde kaput 68° açık. Zaman çizgisini 1 ile 60 arasında sürükle. Kaputu kapalı tutmak için 60. kareyi seç.
- Tüm otomobili taşımak için 00 grubundaki ARAÇ nesnesini kullan. Kaputun dönüşünü 03 grubundaki KAPUT nesnesinin yerel X ekseninden düzenle. Her tekerleğin merkezinde ayrı bir dönüş ekseni bulunur. Kapılar ve bagaj sabittir.
- Motor bölmesinin ortasındaki doğrulanmış boş hacim 1,06 × 1,00 × 0,49 metredir. Modelin ilk konumunda X −0,53 … 0,53 m, Y −1,99 … −0,99 m, Z 0,26 … 0,75 m aralığını kullanabilirsin. Bu, boşluğun içinde kalan kutunun ölçüsüdür.
- Nümerik tuş takımında 0 ile kameraya geç. F12 etkin kameradan tek kare üretir. Stüdyo nesneleri çalışma görünümünde gizlidir ve renderda görünür. Araç ile ışıklar ayrı gruplardadır.

## Yeniden üretim

Blender dosyası doğrudan açılır. Betik yalnızca modeli yeniden üretmek için gerekir. Betiği ayrı bir Blender sürecinde çalıştır. Boş sahneden başlar ve aynı adlı çıktıları yeniler. Varsayılan Windows Arial Bold yazı tipi betik çalışırken gereklidir. Yazı tipi teslim edilen Blender dosyasına gömülüdür.

Proje kökünden PowerShell ile çalıştırılacak komutlar

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe'
& $blender --factory-startup -b --python-exit-code 1 -P Sanat/Egea/Egea.py -- --kaydet Acik Kapali MotorBolmesi Arka Yan
& $blender --factory-startup -b Sanat/Egea/Egea.blend --python-exit-code 1 -P Sanat/Egea/Denetle.py
```

Egea.py ana modelleme betiğidir. Detaylar.py optikleri ve tekerlekleri, Studyo.py kadrajları ve kayıt ayarlarını yönetir. Denetle.py kaput hareketini ve boş hacmi kontrol eder. Ölçüler üretim veya parça uyumluluğu için kullanılmamalıdır.
