using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class matematik : MonoBehaviour
{
    public TextMeshProUGUI soru;
    public TextMeshProUGUI numTrue;
    public TextMeshProUGUI numFalse;
    public TextMeshProUGUI puan;
    public Button btnNewQuestion;

    public GameObject kutu1;
    public GameObject kutu2;
    public GameObject kutu3;
    public GameObject kutu4;

    int number1;
    int number2;

    int op;
	public int res;

    public PlayerData playerData; // Unity Editor'da atayabileceğiniz ScriptableObject
    private Vector3[] originalPositions; // Kutuların orijinal pozisyonlarını saklamak için dizi


    void Start(){
		
        numTrue.text = "True : "+playerData.dogru_sayisi;
        numFalse.text = "False : "+playerData.yanlis_sayisi;
        puan.text = "Skor : "+playerData.puan;
		
		originalPositions = new Vector3[4]; // Kutu sayısı kadar orijinal pozisyon saklamak için dizi oluşturuluyor
        StoreOriginalPositions(); // Başlangıçta kutuların orijinal pozisyonlarını sakla
		NewQuestion();
		
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;		
    }
	
    void Update(){
		
        numTrue.text = "True : "+playerData.dogru_sayisi;
        numFalse.text = "False : "+playerData.yanlis_sayisi;
        puan.text = "Skor : "+playerData.puan;
    }
	
    void StoreOriginalPositions()
    {
        originalPositions[0] = kutu1.transform.position;
        originalPositions[1] = kutu2.transform.position;
        originalPositions[2] = kutu3.transform.position;
        originalPositions[3] = kutu4.transform.position;
    }
	
    public void NewQuestion(){
		
        number1 = Random.Range(1, 20);     // birinci sayı için
        number2 = Random.Range(1, 20);     // ikinci için
        op = Random.Range(1, 5);            // işlem için

        switch (op)
        {
            case 1: // Toplama
                soru.text = number1 + " + " + number2;
                res = number1 + number2;
                break;

            case 2: // Çıkarma (pozitif sonuç)
                if (number2 > number1)
                {
                    int temp = number1;
                    number1 = number2;
                    number2 = temp;
                }

                soru.text = number1 + " - " + number2;
                res = number1 - number2;
                break;

            case 3: // Çarpma
                soru.text = number1 + " x " + number2;
                res = number1 * number2;
                break;

            case 4: // Bölme (tam sonuç)
                number2 = Random.Range(1, 11);
                res = Random.Range(1, 11);

                number1 = number2 * res;

                soru.text = number1 + " / " + number2;
                break;
        }
		
        // Doğru cevabı bir cevap kutusuna yerleştir
        int correctAnswerBox = Random.Range(1, 5);
        SetCorrectAnswer(correctAnswerBox);

        ResetBoxPositions(); // Kutuları orijinal pozisyonlarına geri döndür
        // Yanlış cevapları diğer kutulara yerleştir
        SetRandomAnswers(correctAnswerBox);
		playerData.cevap=res;

    }

    // Doğru cevabı belirli bir kutuya yerleştirir
    void SetCorrectAnswer(int correctBox)
    {
        TextMeshProUGUI correctText = GetChildText(GetKutu(correctBox));
        correctText.text = res.ToString();
	}

    // Yanlış cevapları diğer kutulara yerleştirir
    void SetRandomAnswers(int correctBox)
    {
        for (int i = 1; i <= 4; i++)
        {
            if (i != correctBox)
            {
                SetRandomAnswer(GetKutu(i));
            }
        }
    }

    // GameObject'in altındaki TextMeshPro nesnesini döndürür
    TextMeshProUGUI GetChildText(GameObject parentObject)
    {
        TextMeshProUGUI textComponent = parentObject.GetComponentInChildren<TextMeshProUGUI>();
        return textComponent;
    }

    // Bir GameObject'in altındaki TextMeshPro nesnesine rastgele bir değer atar
    void SetRandomAnswer(GameObject parentObject)
    {
        TextMeshProUGUI textComponent = GetChildText(parentObject);
        if (textComponent != null)
        {
            textComponent.text = GetRandomNumber().ToString();
        }
    }

    // Rastgele bir sayı döndürür
    int GetRandomNumber()
    {
        return Random.Range(1, 100);
    }

    // Kutu numarasına göre ilgili GameObject'i döndürür
    GameObject GetKutu(int kutuNumarasi)
    {
        switch (kutuNumarasi)
        {
            case 1:
                return kutu1;
            case 2:
                return kutu2;
            case 3:
                return kutu3;
            case 4:
                return kutu4;
            default:
                return null;
        }
    }
    void ResetBoxPositions()
    {
        kutu1.transform.position = originalPositions[0];
        kutu2.transform.position = originalPositions[1];
        kutu3.transform.position = originalPositions[2];
        kutu4.transform.position = originalPositions[3];
    }	
	
	
}
