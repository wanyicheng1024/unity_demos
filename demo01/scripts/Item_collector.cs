using System;
using UnityEngine;
using UnityEngine.UI;
using static AllControl;

public class Item_collector : MonoBehaviour
{

    int cherries = GameManager.Instance.score;
    [SerializeField] private Text cherriesText;
    [SerializeField] private AudioSource collectSoundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cherry"))
        {
            collectSoundEffect.Play();
            Destroy(collision.gameObject);
            cherries += 1;
            cherriesText.text = "Cherries: " + cherries;

            GameManager.Instance.score = cherries;
        }
    }
}
