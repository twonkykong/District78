using System;
using System.Collections.Generic;
using UnityEngine;
#if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
using YG;
using YG.Utils.Pay;
#endif
namespace District78
{
    public sealed partial class DistrictGame
    {
        bool paidScreen;
        static readonly string[] ProductIds={"coins_small","coins_medium","coins_large","no_interstitial"};
        static readonly int[] ProductAmounts={2500,15000,50000,0};
#if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
        readonly Queue<PaymentTransaction> paidQueue=new Queue<PaymentTransaction>();
        bool paidBusy,paidSubscribed,buyPending;
        float buyStarted;
        void InitializePaid(){}
        void PaidReady(){
            if(paidSubscribed||!YG2.isSDKEnabled)return;
            paidSubscribed=true;
            YG2.onPurchaseReceived+=ReceivePaid;YG2.onGetPendingPurchases+=PendingPaid;
            YG2.onPurchaseFailed+=FailedPaid;YG2.onGetPayments+=CatalogPaid;
            YG2.onPurchaseConsumed+=ConsumedPaid;YG2.onPurchaseConsumeFailed+=ConsumeFailedPaid;
            Debug.Log("[D78 PAY] SDK ready; catalog="+YG2.purchases.Length+"; requesting pending transactions");
            YG2.GetPendingPurchases();
        }
        void DisposePaid(){if(!paidSubscribed)return;YG2.onPurchaseReceived-=ReceivePaid;YG2.onGetPendingPurchases-=PendingPaid;YG2.onPurchaseFailed-=FailedPaid;YG2.onGetPayments-=CatalogPaid;YG2.onPurchaseConsumed-=ConsumedPaid;YG2.onPurchaseConsumeFailed-=ConsumeFailedPaid;}
        void ConsumedPaid(string token){Debug.Log("[D78 PAY] Transaction confirmed");}
        void ConsumeFailedPaid(string token){Debug.LogWarning("[D78 PAY] Confirmation failed; will restore on next launch");}
        void CatalogPaid(){Debug.Log("[D78 PAY] Catalog received "+YG2.purchases.Length);}
        void FailedPaid(string id){buyPending=false;Debug.LogWarning("[D78 PAY] Purchase failed "+id);Notify(L("Покупка не завершена","Purchase not completed"));}
        void PendingPaid(PaymentTransaction[] items){Debug.Log("[D78 PAY] Pending count "+(items==null?0:items.Length));if(items!=null)foreach(var x in items)ReceivePaid(x);}
        void ReceivePaid(PaymentTransaction x){buyPending=false;if(x==null||string.IsNullOrEmpty(x.purchaseToken))return;paidQueue.Enqueue(x);ProcessPaid();}
        void ProcessPaid(){
            if(paidBusy||paidQueue.Count==0)return;
            var x=paidQueue.Dequeue();int index=Array.IndexOf(ProductIds,x.productID);
            if(index<0){Debug.LogWarning("[D78 PAY] Unknown product "+x.productID);ProcessPaid();return;}
            if(!YG2.infoYG.Storage.saveCloud||YG2.infoYG.Payments.AutoConsume){Debug.LogError("[D78 PAY] Require cloud storage and manual consumption");return;}
            paidBusy=true;var tokens=new List<string>(save.processedPurchases??new string[0]);
            if(!tokens.Contains(x.purchaseToken)){tokens.Add(x.purchaseToken);save.processedPurchases=tokens.ToArray();save.money+=ProductAmounts[index];if(index==3)save.noInterstitial=true;ads.NoInterstitial=save.noInterstitial;}
            save.lastSeen=DateTime.UtcNow.Ticks;
            YG2.saves.district78Json=JsonUtility.ToJson(save);
            Debug.Log("[D78 PAY] Saving transaction "+x.productID);
            YG2.SaveProgress(ok=>{
                if(ok){save.StoreLocal();YG2.ConsumePurchaseByToken(x.purchaseToken);Notify(L("Покупка получена","Purchase received"));}
                else {Debug.LogWarning("[D78 PAY] Save failed; token remains unconsumed");Notify(L("Сохранение не подтверждено. Покупка будет восстановлена.","Save not confirmed. Purchase will be restored."));}
                paidBusy=false;if(paidScreen&&mode==Mode.Menu&&title.text==L("МАГАЗИН","SHOP"))PaidShop();ProcessPaid();
            });
        }
        void BuyPaid(string id){
            if(paidBusy||buyPending||!YG2.isSDKEnabled||YG2.infoYG.Payments.AutoConsume||!YG2.infoYG.Storage.saveCloud){Notify(L("Покупки пока недоступны","Purchases not ready"));return;}
            var product=YG2.PurchaseByID(id);if(product==null||string.IsNullOrEmpty(product.price))return;
            buyPending=true;buyStarted=Time.realtimeSinceStartup;Debug.Log("[D78 PAY] Buy "+id);YG2.BuyPayments(id);
        }
        void TickPaid(){if(buyPending&&Time.realtimeSinceStartup-buyStarted>120)buyPending=false;}
#else
        void InitializePaid(){}
        void PaidReady(){}
        void DisposePaid(){}
        void TickPaid(){}
#endif
        void PaidShop(){
            paidScreen=true;var actions=new List<(string,Action)>();
            string body=L("Добровольные покупки. Цены из каталога платформы.","Optional purchases. Prices from platform catalog.");
#if YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
            string[] labels={"2500 ₽","15000 ₽","50000 ₽",L("БЕЗ ПРИНУДИТЕЛЬНОЙ РЕКЛАМЫ","NO FORCED ADS")};
            for(int i=0;i<ProductIds.Length;i++){string id=ProductIds[i];var product=YG2.PurchaseByID(id);if(product==null||string.IsNullOrEmpty(product.price)||(i==3&&save.noInterstitial))continue;actions.Add((labels[i]+" · "+product.price,()=>BuyPaid(id)));}
            if(actions.Count==0)body+="\n"+L("Каталог пока пуст. Проверьте товары в консоли Яндекса.","Catalog empty. Check products in Yandex console.");
#else
            body+="\n"+L("Требуется совместимый модуль Payments и Storage с подтверждением транзакций.","Compatible Payments and Storage transaction APIs required.");
#endif
            actions.Add((L("НАЗАД","BACK"),()=>{paidScreen=false;CoinMenu();}));
            Window(L("МАГАЗИН","SHOP"),body+"\n"+save.money+" ₽",actions.ToArray());
        }
        void ReviewGame(){
#if YandexGamesPlatform_yg && Review_yg
            Debug.Log("[D78 REVIEW] ready="+YG.YG2.isSDKEnabled+" canShow="+YG.YG2.reviewCanShow);
            if(YG.YG2.isSDKEnabled&&YG.YG2.reviewCanShow){Debug.Log("[D78 REVIEW] Request");YG.YG2.ReviewShow();return;}
#endif
            Notify(L("Оценка сейчас недоступна","Review currently unavailable"));
        }
    }
}
