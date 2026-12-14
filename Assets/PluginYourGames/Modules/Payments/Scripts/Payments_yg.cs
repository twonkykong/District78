using System;
using YG.Insides;
using YG.Utils.Pay;

namespace YG
{
    public partial class YG2
    {
        public static Purchase[] purchases = new Purchase[0];
        public static string langPayments = "ru";

        public static Action onGetPayments;
        public static Action<string> onPurchaseSuccess;
        public static Action<string> onPurchaseFailed;
        public static Action<PaymentTransaction> onPurchaseReceived;
        public static Action<PaymentTransaction[]> onGetPendingPurchases;
        public static Action<string> onPurchaseConsumed,onPurchaseConsumeFailed;
#if UNITY_EDITOR
        static readonly System.Collections.Generic.List<PaymentTransaction> pending = new System.Collections.Generic.List<PaymentTransaction>();
#endif
        public static void GetPendingPurchases(){
#if UNITY_EDITOR
            onGetPendingPurchases?.Invoke(pending.ToArray());
#elif YandexGamesPlatform_yg
            ((PlatformYG2)iPlatform).D78Pending();
#endif
        }
        public static void ConsumePurchaseByToken(string token){
#if UNITY_EDITOR
            int i=pending.FindIndex(x=>x.purchaseToken==token);
            if(i>=0){pending.RemoveAt(i);onPurchaseConsumed?.Invoke(token);}else onPurchaseConsumeFailed?.Invoke(token);
#elif YandexGamesPlatform_yg
            ((PlatformYG2)iPlatform).D78Consume(token);
#endif
        }
#if UNITY_EDITOR
        internal static void SimulateTransaction(string id){
            var tx=new PaymentTransaction{productID=id,purchaseToken=Guid.NewGuid().ToString("N")};
            pending.Add(tx);onPurchaseReceived?.Invoke(tx);PauseGame(false);
        }
#endif

        [InitYG]
        private static void InitPayments()
        {
#if UNITY_EDITOR
            // Reset static for ECS
            onGetPayments = null;
            onPurchaseSuccess = null;
            onPurchaseFailed = null;
            onPurchaseReceived=null;onGetPendingPurchases=null;onPurchaseConsumed=null;onPurchaseConsumeFailed=null;pending.Clear();

            purchases = infoYG.Payments.purshases;
            langPayments = "ru";
#if EnvirData_yg
            langPayments = infoYG.Simulation.language;
#endif
            onGetPayments?.Invoke();
#else
            iPlatform.InitPayments();
#endif
        }

        public static void BuyPayments(string id)
        {
            PauseGame(true);
#if !UNITY_EDITOR
            iPlatform.BuyPayments(id);
#else
            Message($"Buy Payment. ID: {id}");
            AdvCallingSimulation.PaymentsBuy(id);
#endif
        }

        public static void ConsumePurchases(bool onPurchaseSuccess)
        {
            iPlatform.ConsumePurchases(onPurchaseSuccess);
        }
        public static void ConsumePurchases()
        {
            iPlatform.ConsumePurchases(true);
        }

        public static void ConsumePurchaseByID(string id, bool onPurchaseSuccess)
        {
            iPlatform.ConsumePurchaseByID(id, onPurchaseSuccess);
        }
        public static void ConsumePurchaseByID(string id)
        {
            iPlatform.ConsumePurchaseByID(id, true);
        }

        public static Purchase PurchaseByID(string ID)
        {
            for (int i = 0; i < purchases.Length; i++)
            {
                if (purchases[i].id == ID)
                {
                    return purchases[i];
                }
            }

            return null;
        }
    }
}

namespace YG.Utils.Pay
{
    [Serializable]
    public class PaymentTransaction { public string productID,purchaseToken; }
    [Serializable] public class TransactionList { public PaymentTransaction[] items; }
    [Serializable]
    public class Purchase
    {
        public string id;
        public string title;
        public string description;
        public string imageURI;
        public string price;
        public string priceValue;
        public string priceCurrencyCode;
        public string currencyImageURL;
        public bool consumed;
    }
}

namespace YG.Insides
{
    public static partial class YGInsides
    {
        public static void OnPurchaseSuccess(string id)
        {
            YG2.onPurchaseSuccess?.Invoke(id);
            YG2.PauseGame(false);
        }

        public static void OnPurchaseFailed(string id)
        {
            YG2.onPurchaseFailed?.Invoke(id);
            YG2.PauseGame(false);
        }
    }
}