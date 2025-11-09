using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class MeyveToplama : MonoBehaviour
{
    [SerializeField] private ScoreTablosuu skortablosu;

    private void Start()
    {
        skortablosu = GameObject.Find("ScoreTablosuu").GetComponent<ScoreTablosuu>() ;
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (this.tag)
        {
            case "Elma":
                skortablosu.SkorEkle(2);
                Destroy(this.gameObject);
                break;

            case "Domates":
                skortablosu.SkorEkle(1);
                Destroy(this.gameObject);
                break;

            case "Muz":
                skortablosu.SkorEkle(3);
                Destroy(this.gameObject);
                break;

            case "Kavun":
                skortablosu.SkorEkle(4);
                Destroy(this.gameObject);
                break;
            case "Acı Biber":
                skortablosu.SkorEksilt(10);
                Destroy(this.gameObject);
                break;

        }

    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Ground")
        {
            Destroy(this.gameObject);
        }
    }
}