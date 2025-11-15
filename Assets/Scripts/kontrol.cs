using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class kontrol : MonoBehaviour
{
	
    public PlayerData playerData; // Unity Editor'da atayabileceğiniz ScriptableObject
    private Color orijinalRenk;
	private TextMeshProUGUI textComponent;
    
	// Start is called before the first frame update
    void Start()
    {

    }	

    void OnMouseDown()
    {
		// Tıklanan nesnenin materyalini al
        Renderer rend = GetComponent<Renderer>();

        // Eğer materyal alınabiliyorsa
        if (rend != null)
        {
            // Tıklanan nesnenin orijinal rengini sakla
            orijinalRenk = rend.material.color;

            // Yeni bir renk oluştur (örneğin, mavi)
            Color yeniRenk = Color.red;

            // Tıklanan nesnenin rengini yeni renkle değiştir
            rend.material.color = yeniRenk;
        }
		/**/
		// Fare tıklamasının dünya koordinatlarını al
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Raycast kullanarak tıklanan noktayı belirle
            if (Physics.Raycast(ray, out hit))
            {
                // Tıklanan nesnenin altındaki metin nesnesini al
                GameObject textObject = GetChildTextObject(hit.transform.gameObject);

                // Metin nesnesi bulundu mu?
                if (textObject != null)
                {
                    // Burada istediğiniz işlemi yapabilirsiniz, örneğin metnin içeriğini yazdırabilirsiniz
                    textComponent = textObject.GetComponent<TextMeshProUGUI>();
                    if (textComponent != null)
                    {

						int gecerli_soru = playerData.cevap;
						int verilen_cevap = int.Parse(textComponent.text);
						
						int dogru_say = playerData.dogru_sayisi;
						int yanlis_say = playerData.yanlis_sayisi;
												
						if(gecerli_soru==verilen_cevap){
							playerData.dogru_sayisi++;
							playerData.puan++;
							string scene=playerData.level;
							SceneManager.LoadScene(scene);
						}
						else{
							playerData.yanlis_sayisi++;                        
						}
					}
				}

			}		
    }

    void OnMouseUp()
    {
        // Tıklanan nesnenin materyalini al
        Renderer rend = GetComponent<Renderer>();

        // Eğer materyal alınabiliyorsa ve tıklanan nesnenin orijinal rengi saklanmışsa
        if (rend != null && orijinalRenk != null)
        {
            // Tıklanan nesnenin rengini orijinal rengiyle değiştir
            rend.material.color = orijinalRenk;
        }
    }



    // Tıklanan nesnenin altında metin nesnesini içeren child objeyi alır
    private GameObject GetChildTextObject(GameObject parentObject)
    {
        foreach (Transform child in parentObject.transform)
        {
            if (child.gameObject.GetComponent<TextMeshProUGUI>() != null)
            {
                return child.gameObject;
            }
        }
        return null;
    }

    // Fare tıklamasını işler
    private void Update()
    {

    }
}
