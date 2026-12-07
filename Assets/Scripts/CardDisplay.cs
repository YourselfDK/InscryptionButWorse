using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Productions;

public class CardDisplay : MonoBehaviour
{
    public Card cardData;
    public Image cardImage;
    public TMP_Text nameText;
    public TMP_Text healthText;
    public TMP_Text damageText;
    public Image[] typeImages;
    public Image displayImage;

    private Color[] cardColors =
    {
        new Color(0.0f, 0.3921569f, 0.0f), // Beast
        new Color(0.2941177f, 0.0f, 0.509804f), // Undead
        new Color(0.5450981f, 0.0f, 0.0f), // Magickal
        new Color(0.0f, 0.0f, 0.5019608f) // Technology
    };

    private Color[] typeColors =
{
        Color.green, // Beast
        Color.purple, // Undead
        Color.red, // Magickal
        Color.blue // Technology
    };

    public void UpdateCardDisplay()
    {
        // Update the main cards image color based on its first card type
        cardImage.color = cardColors[(int)cardData.cardType[0]];

        nameText.text = cardData.cardName;
        healthText.text = cardData.health.ToString();
        damageText.text = cardData.damage.ToString();
        // To show multiple values in one text object:
        // damageText.text = $"{cardData.damageMin} - {cardData.damageMax}";
        displayImage.sprite = cardData.cardSprite;


        // Update type images
        for (int i = 0; i < typeImages.Length; i++)
        {
            if (i < cardData.cardType.Count)
            {
                typeImages[i].gameObject.SetActive(true);
                typeImages[i].color = typeColors[(int)cardData.cardType[i]];
            }
            else
            {
                typeImages[i].gameObject.SetActive(false);
            }
        }
    }
}
