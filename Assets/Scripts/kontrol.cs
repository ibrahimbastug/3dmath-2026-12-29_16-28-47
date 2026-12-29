using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class kontrol : MonoBehaviour
{
    public PlayerData playerData;

    private Color orijinalRenk;
    private Renderer rend;
    private TextMeshProUGUI textComponent;

    private void Start()
    {
        rend = GetComponent<Renderer>();

        GameObject textObject = GetChildTextObject(gameObject);

        if (textObject != null)
        {
            textComponent = textObject.GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnMouseDown()
    {
        if (rend != null)
        {
            orijinalRenk = rend.material.color;
            rend.material.color = Color.red;
        }

        if (textComponent == null)
        {
            Debug.LogError("TextMeshProUGUI bulunamadı!");
            return;
        }

        int verilenCevap;

        if (!int.TryParse(textComponent.text, out verilenCevap))
        {
            Debug.LogError("Metin sayıya çevrilemedi: " + textComponent.text);
            return;
        }

        if (playerData.cevap == verilenCevap)
        {
            playerData.dogru_sayisi++;
            playerData.puan++;

            SceneManager.LoadScene(playerData.level);
        }
        else
        {
            playerData.yanlis_sayisi++;
        }
    }

    private void OnMouseUp()
    {
        if (rend != null)
        {
            rend.material.color = orijinalRenk;
        }
    }

    private GameObject GetChildTextObject(GameObject parentObject)
    {
        foreach (Transform child in parentObject.transform)
        {
            TextMeshProUGUI tmp = child.GetComponent<TextMeshProUGUI>();

            if (tmp != null)
            {
                return child.gameObject;
            }
        }

        return null;
    }
}