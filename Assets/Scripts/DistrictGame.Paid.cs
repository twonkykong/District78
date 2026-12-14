using UnityEngine;
namespace District78
{
    public sealed partial class DistrictGame
    {
        void PaidShop()
        {
            Window(L("МАГАЗИН","SHOP"),L("Платные покупки пока недоступны. Все занятия и улучшения можно открыть игровым путём.","Paid purchases are currently unavailable. All activities and upgrades can be unlocked by playing."),
                (L("БЕСПЛАТНЫЕ МОНЕТЫ","FREE COINS"),CoinMenu),(L("НАЗАД","BACK"),World));
        }
    }
}
