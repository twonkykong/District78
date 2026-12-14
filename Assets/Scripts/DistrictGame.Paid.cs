using System;
using System.Collections.Generic;
using UnityEngine;
#if D78_YG2_TOKEN_API && YandexGamesPlatform_yg && Storage_yg && Payments_yg && Authorization_yg && InterstitialAdv_yg && RewardedAdv_yg
using YG;
using YG.Utils.Pay;
#endif
namespace District78
{
    public sealed partial class DistrictGame
    {
#if D78_YG2_TOKEN_API && YandexGamesPlatform_yg && Storage_yg && Payments_yg && Authorization_yg && InterstitialAdv_yg && RewardedAdv_yg
        readonly Queue<PaymentTransaction> paidQueue=new Queue<PaymentTransaction>();
        bool paidBusy,paidSubscribed,paidScreen;
        void InitializePaid(){
            if(paidSubscribed)return;paidSubscribed=true;
            YG2.onPurchaseReceived+=ReceivePaid;YG2.onGetPendingPurchases+=PendingPaid;YG2.onPurchaseFailed+=FailedPaid;
            YG2.onGetPayments+=CatalogPaid;YG2.GetPendingPurchases();
        }
        void DisposePaid(){if(!paidSubscribed)return;YG2.onPurchaseReceived-=ReceivePaid;YG2.onGetPendingPurchases-=PendingPaid;YG2.onPurchaseFailed-=FailedPaid;YG2.onGetPayments-=CatalogPaid;}
        void CatalogPaid(){if(paidScreen&&mode==Mode.Menu&&!paidBusy)PaidShop();}
        void FailedPaid(string id){Notify(L("Покупка не завершена","Purchase not completed"));}
        void PendingPaid(PaymentTransaction[] items){if(items!=null)foreach(var x in items)ReceivePaid(x);}
        void ReceivePaid(PaymentTransaction x){if(x==null||string.IsNullOrEmpty(x.purchaseToken))return;paidQueue.Enqueue(x);ProcessPaid();}
        void ProcessPaid(){
            if(paidBusy||paidQueue.Count==0)return;
            var x=paidQueue.Dequeue();int amount=0;
            switch(x.productID){case "coins_small":amount=2500;break;case "coins_medium":amount=15000;break;case "coins_large":amount=50000;break;case "no_interstitial":break;default:ProcessPaid();return;}
            if(!YG2.infoYG.Storage.saveCloud||YG2.infoYG.Payments.AutoConsume){Notify(L("Покупки требуют облачных сохранений","Purchases require cloud saves"));return;}
            paidBusy=true;var tokens=new List<string>(save.processedPurchases??new string[0]);
            if(!tokens.Contains(x.purchaseToken)){tokens.Add(x.purchaseToken);save.processedPurchases=tokens.ToArray();save.money+=amount;if(x.productID=="no_interstitial")save.noInterstitial=true;ads.NoInterstitial=save.noInterstitial;}
            YG2.saves.district78Json=JsonUtility.ToJson(save);
            YG2.SaveProgress(ok=>{
                if(ok){PlayerPrefs.SetString("district78.v1",JsonUtility.ToJson(save));PlayerPrefs.Save();YG2.ConsumePurchaseByToken(x.purchaseToken);Notify(L("Покупка сохранена","Purchase saved"));}
                else Notify(L("Не удалось подтвердить сохранение. Покупка будет восстановлена.","Save confirmation failed. Purchase will be restored."));
                paidBusy=false;ProcessPaid();if(paidScreen&&mode==Mode.Menu)PaidShop();
            });
        }
        void BuyPaid(string id){if(paidBusy||!YG2.isSDKEnabled||YG2.infoYG.Payments.AutoConsume||!YG2.infoYG.Storage.saveCloud)return;var product=YG2.PurchaseByID(id);if(product!=null&&!string.IsNullOrEmpty(product.price))YG2.BuyPayments(id);}
        void PaidShop(){
            paidScreen=true;var actions=new List<(string,Action)>();
            string[] ids={"coins_small","coins_medium","coins_large","no_interstitial"};
            string[] labels={"2500 ₽","15000 ₽","50000 ₽",L("БЕЗ ПРИНУДИТЕЛЬНОЙ РЕКЛАМЫ","NO FORCED ADS")};
            for(int i=0;i<ids.Length;i++){string id=ids[i];var product=YG2.PurchaseByID(id);if(product==null||string.IsNullOrEmpty(product.price)||(i==3&&save.noInterstitial))continue;actions.Add((labels[i]+" · "+product.price,()=>BuyPaid(id)));}
            actions.Add((L("НАЗАД","BACK"),()=>{paidScreen=false;CoinMenu();}));
            Window(L("МАГАЗИН","SHOP"),L("Добровольные покупки. Цены из каталога платформы.","Optional purchases. Prices from the platform catalog.")+"\n"+save.money+" ₽",actions.ToArray());
        }
#else
        void InitializePaid(){}
        void DisposePaid(){}
        void PaidShop(){Window(L("МАГАЗИН","SHOP"),L("Покупки недоступны на этой платформе.","Purchases unavailable on this platform."),(L("НАЗАД","BACK"),CoinMenu));}
#endif
    }
}
