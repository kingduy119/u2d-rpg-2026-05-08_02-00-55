

using System.Collections.Generic;
using UnityEngine;

public class CardSelectView : MonoBehaviour
{
    [SerializeField] ListView _listCardView;

    public List<CharacterCardSO> SelectCards;


    public void RefreshListCard()
    {
        if (_listCardView != null)
        {
            _listCardView.LoopItemInChild<GamePlayCardSelect>("GamePlayCardSelect", item =>
            {
                var so = SelectCards[Random.Range(0, SelectCards.Count)];
                item.Init(so.CharacterSO, so.Resources);
                item.Visible();
            });
        }
    }
}