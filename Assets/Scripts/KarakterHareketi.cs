using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KarakterHareketi : MonoBehaviour
{
public float donmeHizi = 250f;
public float hareketHizi = 5f;
public float ziplamaGucu = 7f;
Rigidbody rb;
private bool ziplamaYapabilir = true;

void Start()
 {
 rb = gameObject.GetComponent<Rigidbody>();

 }
void Update()
{
// Horizontal sanal ekseninde tanımlanan sağ-sol yön
// tuşlarına veya A-D tuşlarına kullanıcı bastığında
// değişen Horizontal eksen değeri alınır.
float sagaSolaDegeri = Input.GetAxis("Horizontal");
// Kullanıcının klavye girişine göre değişen Horizontal
// sanal eksen değeri ile hareketHizi ve Time.deltaTime
// değeri çarpılarak X (yatay) eksenindeki hareket miktarı
// hesaplanır.
float xHareket = sagaSolaDegeri * hareketHizi * Time.deltaTime;
// Bu komut KarakterHareketi script dosyasının ekleneceği
// oyun nesnesini X (yatay) ekseninde xHareket değeri kadar
// hareket ettirir.
transform.Translate(new Vector3(xHareket, 0, 0));
// Farenin sol tuşuna basılı tutuluyor ise
if (Input.GetMouseButton(0))
{
// Fare hareket ettirildiğine Mouse X isimli eksen ile farenin X
// (yatay) eksendeki değişim değerini alır.
float yataydaFareHareketi = Input.GetAxis("Mouse X");
// Dönme miktarı hesaplanır
float donmeMiktari = yataydaFareHareketi * donmeHizi * Time. deltaTime;
// Script dosyasının eklendiği karakter nesnesi Y ekseninde
// donmeMiktari kadar döndürülür.
transform.Rotate(Vector3.up, donmeMiktari);

// Jump sanal ekseninde tanımlanan klavyedeki space (boşluk)
// tuşuna kullanıcı bastığı anda Ziplama metodu çağrılır.

}
if (ziplamaYapabilir && Input.GetButtonDown("Jump"))
{
Ziplama(ziplamaGucu);
}}
void Ziplama(float ziplamaGucu)
{
// Nesnenin Rigidbody’sine AddForce metodu ile Up (Y) ekseni
// yönünde bir kuvvet uygulanır. Bu nesnenin yukarı doğru
// zıplamasını sağlar.
rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
ziplamaYapabilir = false;
}
void OnCollisionEnter(Collision collision)
{
// KARAKTER nesnesi ile çarpışan nesnenin etiketi Zemin ise
// başka bir ifadeyle KARAKTER nesnesi Terrain ile temas
// etti ise tekrar zıplamaya izin verilir.
if (collision.gameObject.CompareTag("zemin"))
{
ziplamaYapabilir = true;
}
}
}