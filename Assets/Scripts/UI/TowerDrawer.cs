using System.Collections.Generic;
using UnityEngine;

public class TowerDrawer : MonoBehaviour
{
    public Transform cardParent;
    public TowerCard cardTemplate;

    private readonly List<TowerCard> cards = new();

    private void Start()
    {
        cardTemplate.gameObject.SetActive(false);

        foreach (TowerDefinition tower in TowerPlacer.Instance.towers)
        {
            if (tower == null) continue;
            TowerCard card = Instantiate(cardTemplate, cardParent);
            card.gameObject.SetActive(true);
            card.Setup(tower, cards.Count + 1);
            cards.Add(card);
        }
    }

    private void Update()
    {
        for (int i = 0; i < cards.Count && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) cards[i].StartClickPlacement();
    }
}
