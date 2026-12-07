using UnityEngine;
using Productions;
using System.Collections;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

public class HandManager : MonoBehaviour
{
    public DeckManager deckManager;
    public GameObject cardPrefab; // Assign the card prefab in the inspector
    public Transform handTransform; // Center for hand position

    public float fanSpread = -7.5f; // How much your hand is spread
    public float cardSpacing = 150f;
    public float verticalSpacing = 100f;
    public int maxHandSize = 10;

    public List<GameObject> cardsInHand = new List<GameObject>(); // A list of card objects in hand

    void Start()
    {
    }

    public void AddCardToHand(Card cardData)
    {
        // First, check for maxHandSize!
        if (cardsInHand.Count < maxHandSize)
        {
            // Instantiate the card
            GameObject newCard = Instantiate(cardPrefab, handTransform.position, Quaternion.identity, handTransform);
            cardsInHand.Add(newCard);

            // Set the carddata of the instantiated card 
            newCard.GetComponent<CardDisplay>().cardData = cardData;

            UpdateHandVisuals();
        }
    }

    private void Update()
    {
        //UpdateHandVisuals();
        // Might use later for testing
    }

    private void UpdateHandVisuals()
    {
        int cardCount = cardsInHand.Count;

        // This is to avoid a NaN error occuring when exactly 1 card is in hand.
        if (cardCount == 1)
        {
            cardsInHand[0].transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
            cardsInHand[0].transform.localPosition = new Vector3(0f, 0f, 0f);
            return;
        }

        for (int i = 0; i < cardCount; i++)
        {
            // Gives the card a rotation, to look like holding a hand of cards
            float rotationAngle = (fanSpread * (i - (cardCount - 1) / 2f));
            cardsInHand[i].transform.localRotation = Quaternion.Euler(0f, 0f, rotationAngle);

            // Makes some space between the cards, so they dont all overlap
            float horizontalOffset = (cardSpacing * (i - (cardCount - 1) / 2f));

            float normalizedPosition = (2f * i / (cardCount - 1) - 1f); // Normalize position between -1 and 1
            float verticalOffset = verticalSpacing * (1 - normalizedPosition * normalizedPosition);

            // Set card position
            cardsInHand[i].transform.localPosition = new Vector3(horizontalOffset, verticalOffset, 0f);
        }
    }
}
