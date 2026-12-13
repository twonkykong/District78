mergeInto(LibraryManager.library, {
  D78Init: function(ptr) {
    var name=UTF8ToString(ptr);
    var send=function(m,v){SendMessage(name,m,v||"");};
    var p=window.District78SDK={name:name,send:send,sdk:null,ready:false,playing:false};
    var done=function(lang){send("OnSDKReady",lang||"");};
    if(window.YaGames){
      YaGames.init().then(function(s){p.sdk=s;done(s.environment.i18n.lang);}).catch(function(){done("");});
    } else if(window.CrazyGames && window.CrazyGames.SDK){
      var c=window.CrazyGames.SDK;
      Promise.resolve(c.init()).then(function(){p.crazy=c;done("");}).catch(function(){done("");});
    } else done("");
  },
  D78Ready: function(){
    var p=window.District78SDK;if(!p||p.ready)return;p.ready=true;
    if(p.sdk&&p.sdk.features.LoadingAPI)p.sdk.features.LoadingAPI.ready();
  },
  D78Gameplay:function(active){
    var p=window.District78SDK;if(!p||p.playing===!!active)return;p.playing=!!active;
    try{if(p.sdk&&p.sdk.features.GameplayAPI){if(active)p.sdk.features.GameplayAPI.start();else p.sdk.features.GameplayAPI.stop();}
    if(p.crazy){if(active)p.crazy.game.gameplayStart();else p.crazy.game.gameplayStop();}}catch(e){}
  },
  D78Ad:function(reward,requestId){
    var p=window.District78SDK;if(!p)return;
    var id=String(requestId);var closed=false;var close=function(){if(!closed){closed=true;p.send("OnAdClose",id);}};
    try{
      if(p.sdk){
        var callbacks={onOpen:function(){p.send("OnAdOpen",id);},onClose:close,onError:close,onOffline:close};
        if(reward){callbacks.onRewarded=function(){if(!closed)p.send("OnReward",id);};p.sdk.adv.showRewardedVideo({callbacks:callbacks});}
        else p.sdk.adv.showFullscreenAdv({callbacks:callbacks});
      }else if(p.crazy){
        p.crazy.ad.requestAd(reward?"rewarded":"midgame",{adStarted:function(){p.send("OnAdOpen",id);},adFinished:function(){if(reward&&!closed)p.send("OnReward",id);close();},adError:close});
      }else close();
    }catch(e){close();}
  }
});
