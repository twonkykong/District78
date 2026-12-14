using System;
using UnityEngine;
using UnityEngine.UI;

namespace District78
{
    public sealed partial class DistrictGame
    {
        Text localizedWordmark;
        Sprite russianFlag, englishFlag;
        RectTransform languageChoices;
        Button languageRow;

        void RefreshLocalizedBrand()
        {
            if(brandCaption)brandCaption.text=L("Айда на район!","District 78: Life Simulator");
            if(!localizedWordmark&&menuBrand)
            {
                foreach(var label in menuBrand.GetComponentsInChildren<Text>(true))
                    if(label.name=="District wordmark"){localizedWordmark=label;break;}
            }
            if(localizedWordmark)
            {
                localizedWordmark.text=L("АЙДА","DISTRICT");
                localizedWordmark.resizeTextForBestFit=true;
                localizedWordmark.resizeTextMinSize=24;
                localizedWordmark.resizeTextMaxSize=43;
            }
        }

        void HideLanguageChoices()
        {
            if(languageChoices)languageChoices.gameObject.SetActive(false);
            if(languageRow)
            {
                if(languageRow.targetGraphic)languageRow.targetGraphic.enabled=true;
                languageRow=null;
            }
        }

        void ShowLanguageChoices(int index, Action reopen)
        {
            if(index<0||index>=options.Length)return;
            if(!russianFlag)russianFlag=MakeLanguageFlag(false);
            if(!englishFlag)englishFlag=MakeLanguageFlag(true);
            var row=options[index];
            languageRow=row;
            row.onClick.RemoveAllListeners();
            if(row.targetGraphic)row.targetGraphic.enabled=false;
            optionLabels[index].text="";
            if(optionIcons!=null&&index<optionIcons.Length&&optionIcons[index])optionIcons[index].gameObject.SetActive(false);
            if(!languageChoices)
            {
                languageChoices=NewLanguageRect("Language flags",row.transform,Vector2.zero,new Vector2(280,66));
                CreateFlagButton("Russian",false,-76);
                CreateFlagButton("English",true,76);
            }
            languageChoices.SetParent(row.transform,false);
            languageChoices.anchoredPosition=Vector2.zero;
            languageChoices.gameObject.SetActive(true);
            var buttons=languageChoices.GetComponentsInChildren<Button>(true);
            foreach(var button in buttons)
            {
                bool english=button.name=="English";
                bool selected=en==english;
                button.GetComponent<Image>().color=selected?new Color(1f,.77f,.25f):new Color(.43f,.47f,.49f);
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(()=>{
                    audioBus.UI(DistrictAudio.Sound.MenuSelect);
                    en=english;
                    save.language=en?"en":"ru";
                    save.Store();
                    reopen();
                });
            }
        }

        static RectTransform NewLanguageRect(string name,Transform parent,Vector2 position,Vector2 size)
        {
            var obj=new GameObject(name,typeof(RectTransform));
            var rect=(RectTransform)obj.transform;
            rect.SetParent(parent,false);rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
            rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;
            return rect;
        }

        void CreateFlagButton(string name,bool english,float x)
        {
            var rect=NewLanguageRect(name,languageChoices,new Vector2(x,0),new Vector2(128,64));
            var border=rect.gameObject.AddComponent<Image>();
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=border;
            button.transition=Selectable.Transition.None;
            var inner=NewLanguageRect("Flag",rect,Vector2.zero,new Vector2(116,52));
            var image=inner.gameObject.AddComponent<Image>();image.sprite=english?englishFlag:russianFlag;
            image.raycastTarget=false;image.preserveAspect=false;
        }

        static Sprite MakeLanguageFlag(bool english)
        {
            const int w=120,h=54;
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
            tex.name=english?"English flag":"Russian flag";
            tex.filterMode=FilterMode.Bilinear;tex.wrapMode=TextureWrapMode.Clamp;
            var pixels=new Color32[w*h];
            Color32 white=new Color32(255,255,255,255),red=new Color32(205,32,49,255),blue=new Color32(23,54,112,255);
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                Color32 c;
                if(!english)c=y<h/3?red:y<2*h/3?new Color32(0,57,166,255):white;
                else
                {
                    float u=(x+.5f)/w,v=(y+.5f)/h;
                    c=blue;
                    if(Mathf.Abs(v-u)<.12f||Mathf.Abs(v-(1-u))<.12f)c=white;
                    if(Mathf.Abs(v-u)<.045f||Mathf.Abs(v-(1-u))<.045f)c=red;
                    if(Mathf.Abs(u-.5f)<.105f||Mathf.Abs(v-.5f)<.18f)c=white;
                    if(Mathf.Abs(u-.5f)<.06f||Mathf.Abs(v-.5f)<.10f)c=red;
                }
                pixels[y*w+x]=c;
            }
            tex.SetPixels32(pixels);tex.Apply(false,true);
            return Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),100);
        }

        void ReleaseLanguageArt()
        {
            if(russianFlag){Destroy(russianFlag.texture);Destroy(russianFlag);}
            if(englishFlag){Destroy(englishFlag.texture);Destroy(englishFlag);}
        }
    }
}
