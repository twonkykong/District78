#if YandexGamesPlatform_yg
using System.Runtime.InteropServices;
using UnityEngine;
using YG.Insides;
#if NJSON_STORAGE_YG2
using Newtonsoft.Json;
#endif

namespace YG
{
    public partial class PlatformYG2 : IPlatformsYG2
    {
        static readonly System.Collections.Generic.Dictionary<int,System.Action<bool>> d78Callbacks=new System.Collections.Generic.Dictionary<int,System.Action<bool>>();
        static int d78Seq;
        [DllImport("__Internal")] static extern void D78SaveConfirmed_js(string json,int id);
        public void D78SaveConfirmed(System.Action<bool> done){
            int id=++d78Seq;d78Callbacks[id]=done;
            try{D78SaveConfirmed_js(JsonUtility.ToJson(YG2.saves),id);}catch{d78Callbacks.Remove(id);throw;}
        }
        internal static void D78Saved(string result){
            var parts=result.Split('|');if(parts.Length!=2||!int.TryParse(parts[0],out int id)||!d78Callbacks.TryGetValue(id,out var cb))return;
            d78Callbacks.Remove(id);cb?.Invoke(parts[1]=="1");
        }
        [DllImport("__Internal")]
        private static extern string InitCloud_js();

        [DllImport("__Internal")]
        private static extern string LoadCloud_js();

        public void LoadCloud()
        {
            if (!YG2.isSDKEnabled)
            {
                YGInsides.SetLoadSaves(InitCloud_js());
            }
            else
            {
                LoadCloud_js();
            }
        }

        [DllImport("__Internal")]
        private static extern void SaveCloud_js(string jsonData, bool flush);
        public void SaveCloud()
        {
#if NJSON_STORAGE_YG2
            SaveCloud_js(JsonConvert.SerializeObject(YG2.saves), YG2.infoYG.Storage.flush);
#else
            SaveCloud_js(JsonUtility.ToJson(YG2.saves), YG2.infoYG.Storage.flush);
#endif
        }
    }
}

namespace YG.Insides
{
    public partial class YGSendMessage
    {
        public void D78SaveResult(string result)=>PlatformYG2.D78Saved(result);
        public void SetLoadSaves(string data) => YGInsides.SetLoadSaves(data);
    }
}
#endif