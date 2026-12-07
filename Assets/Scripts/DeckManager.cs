using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Productions;

public class DeckManager : MonoBehaviour
{
    public List<Card> allCards = new List<Card>();

    private int currentIndex = 0;

    private void Start()
    {
        // Load all cards from the Resources folder :)
        Card[] cards = Resources.LoadAll<Card>("Cards");

        // Add loaded cards to the allCards list
        allCards.AddRange(cards);

        // For drawing 
        HandManager hand = FindAnyObjectByType<HandManager>();
        for (int i = 0; i < 6; i++)
        {
            DrawCard(hand);
        }
    }

    public void DrawCard(HandManager handManager)
    {
        // If there are no more cards, return to start
        if(allCards.Count == 0)
        return;

        // Adds every card in allCards to an index, where they can be drawn in order
        Card nextCard = allCards[currentIndex];
        handManager.AddCardToHand(nextCard);
        currentIndex = (currentIndex +1) % allCards.Count; 
    }
}
