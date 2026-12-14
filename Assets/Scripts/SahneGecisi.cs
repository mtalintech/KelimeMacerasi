using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshPro’ya sahip UI nesneleri için gerekli
// sınıftır.
using UnityEngine.SceneManagement; // Sahne işlemleri için
// gerekli sınıftır.
public class SahneGecisi : MonoBehaviour
{
// Karakter ve Zorluk açılır listelerini tutacak olan
// değişkenler.
public TMP_Dropdown karakter, zorluk;
void Start()
{
// karakterSecenegi isimli bir PlayerPrefs’ın değeri alınır,
// böyle bir değer yok ise 0 değeri alınır.
int saklananKarakterSecenegi = PlayerPrefs.
GetInt("karakterSecenegi", 0);
// Karakter açılır listesinin seçeneği
// saklananKarakterSecenegi değerine eşitlenir. Bu değer 0
// ise açılır listede Silindir, 1 ise Kapsül ifadesi görünür.
karakter.value = saklananKarakterSecenegi;
}
public void SahneDegistir(string sahneAdi)
{
    // OyunSahnesi aktif olduğunda Karakter açılır listesinin
// seçilen değeri (0 veya 1) karakterSecenegi isimli
// PlayerPrefs olarak belirlenir. OyunSahnesi’nde
// karakterSecenegi değeri okutulur ve bu değere göre oyun
// karakteri olarak silindir veya kapsül aktif edilir.
PlayerPrefs.SetInt("karakterSecenegi", karakter.value);
// PlayerPrefs değerleri cihaza kaydedilir.
PlayerPrefs.Save();
// Belirtilen sahneye geçiş yapılır.
SceneManager.LoadScene(sahneAdi);
}
public void OyunuKapat()
{
// Oyun bir cihazda oynanıyorsa oyundan çıkış yapılır.
Application.Quit();
}
}