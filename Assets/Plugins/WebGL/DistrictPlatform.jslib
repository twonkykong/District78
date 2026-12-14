mergeInto(LibraryManager.library, {
  D78Init: function(ptr) {
    var name=UTF8ToString(ptr);
    var send=function(m,v){SendMessage(name,m,String(v==null?"":v));};
    var p=window.District78SDK={name:name,send:send,sdk:null,ready:false,playing:false};
    p.log=function(message){console.log("[D78 SDK] "+message);send("OnPlatformStatus",message);};
    var done=function(provider,lang){send("OnPlatformProvider",provider);p.log("Initialization complete: "+provider);send("OnSDKReady",lang||"");};
    p.log("Init YaGames="+!!window.YaGames+" CrazyGames="+!!window.CrazyGames);
    if(window.YaGames){
      YaGames.init().then(function(s){p.sdk=s;p.log("YaGames.init resolved; adv="+!!s.adv);done("Yandex",s.environment.i18n.lang);}).catch(function(e){p.log("YaGames.init ERROR "+String(e));done("unavailable","");});
    } else if(window.CrazyGames && window.CrazyGames.SDK){
      var c=window.CrazyGames.SDK;
      Promise.resolve(c.init()).then(function(){p.crazy=c;done("CrazyGames","");}).catch(function(e){p.log("CrazyGames init ERROR "+String(e));done("unavailable","");});
    } else {p.log("No portal SDK found; use Yandex draft, not local WebGL");done("unavailable","");}
  },
  D78Ready: function(){
    var p=window.District78SDK;if(!p||p.ready)return;p.ready=true;
    try{if(p.sdk&&p.sdk.features.LoadingAPI){p.sdk.features.LoadingAPI.ready();p.log("LoadingAPI.ready");}}catch(e){p.log("LoadingAPI ERROR "+String(e));}
  },
  D78Gameplay:function(active){
    var p=window.District78SDK;if(!p||p.playing===!!active)return;p.playing=!!active;
    try{if(p.sdk&&p.sdk.features.GameplayAPI){if(active)p.sdk.features.GameplayAPI.start();else p.sdk.features.GameplayAPI.stop();}
    if(p.crazy){if(active)p.crazy.game.gameplayStart();else p.crazy.game.gameplayStop();}console.log("[D78 SDK] Gameplay "+(active?"start":"stop"));}catch(e){p.log("Gameplay ERROR "+String(e));}
  },
  D78Ad:function(reward,requestId){
    var p=window.District78SDK;if(!p){console.error("[D78 SDK] No bridge");return;}
    var id=String(requestId),closed=false;
    p.log("Ad request #"+id+" type="+(reward?"rewarded":"fullscreen"));
    var close=function(shown){if(!closed){closed=true;p.log("onClose #"+id+" wasShown="+String(shown));p.send("OnAdClose",id);}};
    var error=function(e){p.log("onError #"+id+" "+String(e&&e.message||e));close(false);};
    var open=function(){if(!closed){p.log("onOpen #"+id);p.send("OnAdOpen",id);}};
    var grant=function(){if(!closed){p.log("onRewarded #"+id);p.send("OnReward",id);}};
    try{
      if(p.sdk&&p.sdk.adv){
        var callbacks={onOpen:open,onClose:close,onError:error,onOffline:function(){p.log("onOffline #"+id);close(false);}};
        if(reward){callbacks.onRewarded=grant;p.sdk.adv.showRewardedVideo({callbacks:callbacks});}
        else p.sdk.adv.showFullscreenAdv({callbacks:callbacks});
      }else if(p.crazy){
        p.crazy.ad.requestAd(reward?"rewarded":"midgame",{adStarted:open,adFinished:function(){if(reward)grant();close(true);},adError:error});
      }else {p.log("Ad skipped: portal SDK unavailable");close(false);}
    }catch(e){error(e);}
  }
});
