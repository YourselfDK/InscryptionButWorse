using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Productions;

public class DeckManager : MonoBehaviour
{
    public List<Card> allCards = new List<Card>();

    public int startingHandSize = 6;
    public int currentHandSize;
    public int maxHandSize = 10;

    private int currentIndex = 0;

    private void Start()
    {
        // Load all cards from the Resources folder :)
        Card[] cards = Resources.LoadAll<Card>("Cards");

        // Add loaded cards to the allCards list
        allCards.AddRange(cards);

        // For drawing 
        HandManager hand = FindAnyObjectByType<HandManager>();
        for (int i = 0; i < startingHandSize; i++)
        {
            DrawCard(hand);
        }
    }

    public void DrawCard(HandManager handManager)
    {
        // First, check for maxHandSize!
        if (handManager.cardsInHand.Count < maxHandSize)
        {
            // If there are no more cards, return to start
            if (allCards.Count == 0)
            return;

            // Adds every card in allCards to an index, where they can be drawn in order
            Card nextCard = allCards[currentIndex];
            handManager.AddCardToHand(nextCard);
            currentIndex = (currentIndex + 1) % allCards.Count;
        }
        currentHandSize = handManager.cardsInHand.Count;
    }
}
