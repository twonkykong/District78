using UnityEngine;
namespace District78
{
    public sealed class DistrictAudio : MonoBehaviour
    {
        public AudioSource music, ambience, sfx;
        public AudioClip step, success, hit, click;
        public enum Sound { Grass, Asphalt, Tile, Iron, Bag, Rope, Box, Broom, Hammer, Door, Ball, Coin, Paper, Bird, Traffic, Radio, Crowd, Bell, Domino, Purchase, Whistle, Cloth, MenuOpen, MenuSelect, Dialogue, QuestStart, QuestDone, Use, RopeLanding, Reward, Confirm, Timing, Found, AlbumComplete }
        public AudioClip[] recorded;
        AudioSource[] emitters; AudioClip[] clips;int cursor;float volume=.8f;
        void Awake(){Prepare();}
        void Prepare()
        {
            if(emitters!=null)return;
            emitters=new AudioSource[6];clips=new AudioClip[34];
            for(int i=0;i<emitters.Length;i++){var go=new GameObject("Spatial SFX "+i);go.transform.SetParent(transform,false);var a=go.AddComponent<AudioSource>();a.playOnAwake=false;a.spatialBlend=1;a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=1.6f;a.maxDistance=19;a.dopplerLevel=0;emitters[i]=a;}
        }
        public void Play(AudioClip clip){if(clip&&sfx)sfx.PlayOneShot(clip);}
        public void Mix(float m,float s){volume=s;if(music)music.volume=m;if(ambience)ambience.volume=s*.3f;if(sfx)sfx.volume=s;}
        public void Footstep(Vector3 position)
        {
            Sound kind=Sound.Grass;
            if(Physics.Raycast(position+Vector3.up*.35f,Vector3.down,out RaycastHit hit,1,~(1<<2),QueryTriggerInteraction.Ignore))
            {string n=hit.collider.name.ToLowerInvariant();if(n.Contains("floor")||n.Contains("walk")||n.Contains("pavement")||n.Contains("path"))kind=Sound.Tile;else if(n.Contains("road")||n.Contains("asphalt")||n.Contains("yard")||n.Contains("lane"))kind=Sound.Asphalt;}
            At(kind,position,.45f);
        }
        public void At(Sound sound,Vector3 position,float gain=.8f)
        {
            Prepare();int id=(int)sound;if(!clips[id])clips[id]=recorded!=null&&id<recorded.Length&&recorded[id]?recorded[id]:Generate(sound);
            AudioSource chosen=null;for(int i=0;i<emitters.Length;i++){var a=emitters[(cursor+i)%emitters.Length];if(!a.isPlaying){chosen=a;break;}}
            if(!chosen){if(gain<.5f)return;chosen=emitters[cursor];chosen.Stop();}
            cursor=(cursor+1)%emitters.Length;chosen.transform.position=position;chosen.volume=volume*gain;chosen.pitch=Random.Range(.94f,1.06f);chosen.clip=clips[id];chosen.Play();
        }
        public void UI(Sound sound,float gain=.7f)
        {
            Prepare();int id=(int)sound;if(!clips[id])clips[id]=recorded!=null&&id<recorded.Length&&recorded[id]?recorded[id]:Generate(sound);
            if(sfx)sfx.PlayOneShot(clips[id],gain);
        }
        static AudioClip Generate(Sound kind)
        {
            int id=(int)kind,rate=16000;
            float[] length={.15f,.12f,.10f,.42f,.18f,.22f,.24f,.55f,.34f,.45f,.24f,.32f,.24f,.80f,1.6f,1.1f,1.2f,.45f,.12f,.48f,.65f,.24f,.20f,.09f,.26f,.34f,.45f,.13f,.16f,.48f,.17f,.11f,.35f,.60f};
            int n=Mathf.CeilToInt(rate*length[id]);var data=new float[n];var rng=new System.Random(789+id);float low=0;
            float[] freq={90,140,235,780,70,260,110,55,430,100,95,1240,260,1800,75,440,120,680,550,880,1400,130,440,680,320,780,1040,380,95,880,990,300,1200,1560};
            for(int i=0;i<n;i++)
            {
                float t=i/(float)rate,u=i/(float)n,noise=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,noise,.08f);
                float hz=freq[id],env=Mathf.Min(1,t*120)*Mathf.Pow(1-u,1.7f),tone=Mathf.Sin(t*hz*6.283185f);
                float x=(low*.38f+noise*.1f+tone*.18f)*env;
                switch(kind)
                {
                    case Sound.Grass:x=(low*.55f+noise*.20f)*env;break;
                    case Sound.Asphalt:case Sound.Tile:x=(low*.25f+tone*.28f+noise*.08f)*Mathf.Exp(-t*29);break;
                    case Sound.Iron:case Sound.Hammer:case Sound.Bell:case Sound.Domino:x=(tone*.35f+Mathf.Sin(t*hz*1.63f*6.283185f)*.16f+noise*.06f)*Mathf.Exp(-t*(kind==Sound.Iron?8:20));break;
                    case Sound.Bag:case Sound.Box:case Sound.Ball:x=(Mathf.Sin(6.283185f*(hz*t-45*t*t))*.45f+low*.28f)*Mathf.Exp(-t*19);break;
                    case Sound.Rope:case Sound.Broom:case Sound.Paper:case Sound.Cloth:x=(noise*.31f+low*.45f)*env*(.45f+.55f*Mathf.Abs(Mathf.Sin(t*18)));break;
                    case Sound.Door:x=(low*.30f+Mathf.Sin(t*6.283185f*(140+90*u))*.16f)*env+(u>.75f?noise*.20f*(1-u)*4:0);break;
                    case Sound.Coin:case Sound.Purchase:x=(Mathf.Sin(t*6.283185f*(u<.44f?660:990))*.22f+tone*.09f)*env;break;
                    case Sound.Bird:x=Mathf.Sin(6.283185f*(hz*t+45*Mathf.Sin(t*8)))*.20f*env*Mathf.Pow(Mathf.Abs(Mathf.Sin(t*12)),3);break;
                    case Sound.Traffic:x=(low*.45f+Mathf.Sin(t*hz*6.283185f)*.13f)*env;break;
                    case Sound.Radio:x=(Mathf.Sin(t*220*6.283185f)+Mathf.Sin(t*330*6.283185f)*.5f)*.08f*env+noise*.035f;break;
                    case Sound.Crowd:x=(low*.25f+Mathf.Sin(t*hz*6.283185f)*.07f)*env*(.6f+.4f*Mathf.Sin(t*17));break;
                    case Sound.Whistle:x=tone*.22f*env;break;
                }
                data[i]=Mathf.Clamp(x,-.85f,.85f);
            }
            var clip=AudioClip.Create("D78 "+kind,n,1,rate,false);clip.SetData(data,0);return clip;
        }
    }
}
