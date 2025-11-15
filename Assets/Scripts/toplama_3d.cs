using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class toplama_3d : MonoBehaviour
{

    public float lookSpeed = 2f;
    public float lookXLimit = 45f;


    public PlayerData playerData; // Unity Editor'da atayabileceðiniz ScriptableObject
    private Vector3 playerPosition; // Oyuncu pozisyonunu saklamak için
    private float x, y, z;
    public TMP_Text scoreText; // Inspector’dan atanacak

    private CharacterController controller;

    void Start()
    {
        scoreText.text = "Skor:" + playerData.toplanan;

    }



    void Update()
    {

       

    }
    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "toplanacak")
        {
            string sceneName = SceneManager.GetActiveScene().name;
            playerData.level = sceneName;
            playerData.toplanan++;

            playerData.toplanan_nesne.Add(collision.gameObject.name);
            playerData.playerPosition = transform.position;
            playerData.is_saved = true;
            Destroy(collision.gameObject);
            SceneManager.LoadScene("quiz");
        }


    }
}
