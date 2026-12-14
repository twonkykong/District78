using System;
using System.Collections.Generic;
using UnityEngine;
namespace District78
{
    public sealed partial class DistrictGame
    {
        void InitializePaid(){}
        void DisposePaid(){}
        void PaidShop(){Window(L("МАГАЗИН","SHOP"),L("Покупки недоступны на этой платформе.","Purchases unavailable on this platform."),(L("НАЗАД","BACK"),CoinMenu));}
    }
}
