using System.Collections.Generic;
using UnityEngine;
using static District78.Editor.D78Art;

namespace District78.Editor
{
    internal static class D78LongTycoon
    {
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static DistrictSpot Add(Transform root,List<DistrictSpot> all,string ru,string en,SpotKind kind,Vector3 position,int id=0)
        {
            var s=D78World.Spot(root,ru,en,kind,position,0);s.contentId=id;all.Add(s);return s;
        }
        internal static void Home(Transform apt,DistrictEmpire data,List<DistrictSpot> all)
        {
            // Doorway at the back of the first room; leave existing side walls in place.
            var back=apt.Find("Apartment back wall");if(back)UnityEngine.Object.DestroyImmediate(back.gameObject);
            foreach(float x in new[]{-3.8f,3.8f})Part("Apartment rear partition",apt,V(x,1.55f,5),V(4.4f,3.1f,.2f),Wall,true);
            var barrier=Part("Extension locked",apt,V(0,1.5f,5),V(3.2f,3,.2f),Wood,true);
            var extension=Node("Kitchen and study",apt,V(0,0,10)).transform;
            data.homeExtension=extension.gameObject;
            // Hide the locked doorway when the expansion is enabled.
            var state=extension.gameObject.AddComponent<DistrictHomeDoor>();state.locked=barrier;
            Part("Kitchen floor",extension,V(0,.04f,0),V(12,.12f,10),Path,true);
            Part("Kitchen back wall",extension,V(0,1.55f,5),V(12,3.1f,.20f),Wall,true);
            foreach(float x in new[]{-6f,6f})Part("Kitchen side wall",extension,V(x,1.55f,0),V(.2f,3.1f,10),Wall,true);
            D78World.Sign(extension,"КУХНЯ • КАБИНЕТ",V(0,2.55f,4.87f),Red,.027f);
            Add(apt,all,"РАСШИРИТЬ КВАРТИРУ","EXPAND HOME",SpotKind.HomeExpansion,V(0,0,3.2f));
            Add(apt,all,"ОТДОХНУТЬ","REST",SpotKind.HomeRest,V(-3,0,1.5f));
            Add(extension,all,"МЕБЕЛЬ","FURNITURE",SpotKind.Furniture,V(0,0,0));
            for(int i=10;i<24;i++)
            {
                var g=Node("Furniture "+i,extension,Vector3.zero);data.furniture[i]=g;var t=g.transform;
                switch(i)
                {
                    case 10:Part("Fridge",t,V(-4.8f,1,3.7f),V(1.05f,2,1.05f),Cream,true);Part("Handle",t,V(-4.42f,1.1f,3.12f),V(.08f,.48f,.10f),Metal);break;
                    case 11:Part("Stove",t,V(-3.5f,.5f,3.7f),V(1.10f,1,.95f),White,true);for(int k=0;k<4;k++)Form("Burner",t,V(-3.75f+(k%2)*.5f,1.03f,3.45f+(k/2)*.5f),V(.30f,.045f,.30f),Roof,"tube");break;
                    case 12:Part("Cabinets",t,V(-1.65f,.5f,4.15f),V(2.4f,1,.8f),Wood,true);Part("Countertop",t,V(-1.65f,1.02f,4.15f),V(2.45f,.08f,.86f),Cream);break;
                    case 13:Part("Sink cabinet",t,V(0.35f,.48f,4.15f),V(1.0f,.96f,.8f),Wood,true);Part("Sink",t,V(.35f,.99f,4.15f),V(.82f,.06f,.65f),Metal);Rod("Tap",t,V(.35f,1,4.43f),V(.35f,1.3f,4.43f),.055f,Metal);break;
                    case 14:Part("Dining table",t,V(-2.9f,.86f,.5f),V(2.1f,.14f,1.4f),Wood,true);Part("Table pedestal",t,V(-2.9f,.43f,.5f),V(.26f,.86f,.26f),Metal);break;
                    case 15:foreach(float z in new[]{-.65f,1.65f}){Part("Chair seat",t,V(-2.9f,.48f,z),V(.62f,.13f,.62f),Blue,true);Part("Chair back",t,V(-2.9f,.80f,z+Mathf.Sign(z)*.27f),V(.62f,.53f,.12f),Blue);}break;
                    case 16:foreach(float x in new[]{-4.9f,-3.3f})Part("Curtain",t,V(x,2.1f,4.85f),V(.62f,1.35f,.05f),Teal);break;
                    case 17:Part("Wallpaper",t,V(0,1.55f,4.88f),V(11.5f,2.8f,.025f),Cream);break;
                    case 18:foreach(float x in new[]{3.5f,4.2f}){Rod("Dumbbell",t,V(x-.25f,.19f,-2.8f),V(x+.25f,.19f,-2.8f),.06f,Metal);foreach(float dx in new[]{-.2f,.2f})Form("Weight",t,V(x+dx,.19f,-2.8f),V(.25f,.24f,.24f),Roof);}break;
                    case 19:Part("Desk",t,V(4,.78f,2.8f),V(2.1f,.13f,1.1f),Wood,true);Part("Desk pedestal",t,V(4.7f,.36f,2.8f),V(.55f,.72f,.9f),Wood);break;
                    case 20:Part("Dresser",t,V(5,.55f,.6f),V(1.3f,1.1f,.75f),Wood,true);for(int k=0;k<3;k++)Part("Drawer pull",t,V(5,.28f+k*.32f,.19f),V(.25f,.06f,.05f),Gold);break;
                    case 21:Form("Clock",t,V(0,2.35f,4.82f),V(.55f,.55f,.08f),Gold);Rod("Hand",t,V(0,2.35f,4.75f),V(.10f,2.51f,4.75f),.025f,Roof);break;
                    case 22:for(int k=0;k<3;k++){Part("Picture frame",t,V(2+k*1.1f,2.08f,4.85f),V(.8f,.65f,.065f),Wood);Part("Picture",t,V(2+k*1.1f,2.08f,4.80f),V(.66f,.50f,.035f),k%2==0?Teal:Gold);}break;
                    case 23:foreach(float x in new[]{3.1f,4.7f})Rod("Home bar upright",t,V(x,0,-3.7f),V(x,2.2f,-3.7f),.10f,Metal);Rod("Home bar",t,V(3.1f,2.2f,-3.7f),V(4.7f,2.2f,-3.7f),.08f,Red);break;
                }
            }
        }
        internal static Transform Upper(Transform gym,DistrictEmpire data,List<DistrictSpot> all)
        {
            var upper=Node("Club second floor",gym,V(0,4.05f,0)).transform;data.secondFloor=upper.gameObject;
            Part("Second floor slab",upper,V(0,.04f,0),V(20,.22f,22),Path,true);
            Part("Upper rear wall",upper,V(0,1.6f,11),V(20,3.2f,.24f),Brick,true);
            foreach(float x in new[]{-10f,10f})Part("Upper side wall",upper,V(x,1.6f,0),V(.24f,3.2f,22),Wall,true);
            Part("Upper safety front",upper,V(0,.72f,-11),V(20,1.44f,.24f),Blue,true);
            D78World.Sign(upper,"2 ЭТАЖ • КЛУБ 78",V(0,2.45f,10.82f),Red,.046f);
            data.clubUpper=Node("Upper arrival",upper,V(0,.16f,-8.6f)).transform;
            Add(gym,all,"ВТОРОЙ ЭТАЖ","SECOND FLOOR",SpotKind.ClubFloor,V(0,0,-7.2f));
            Add(upper,all,"НА ПЕРВЫЙ ЭТАЖ","GROUND FLOOR",SpotKind.ClubDown,V(0,.16f,-9.6f));
            Add(upper,all,"ТРЕНАЖЁРЫ","EQUIPMENT",SpotKind.ClubEquipment,V(0,.16f,-6.5f));
            Add(upper,all,"КАССА","CASHIER",SpotKind.ClubCashier,V(0,.16f,-3.8f));
            return upper;
        }
        internal static void Outer(Transform root,List<DistrictSpot> all)
        {
            Vector3[] places={V(-58,0,18),V(58,0,18),V(0,0,-59)};
            for(int i=0;i<places.Length;i++)
            {
                var g=Node("District post "+i,root,places[i]).transform;
                Part("Post counter",g,V(0,.6f,0),V(2.4f,1.2f,.85f),Blue,true);
                Part("Post canopy",g,V(0,2.3f,0),V(3.0f,.18f,1.4f),Red);
                foreach(float x in new[]{-1.25f,1.25f})Rod("Post pillar",g,V(x,0,.4f),V(x,2.3f,.4f),.10f,Metal);
                D78World.Sign(g,"ПОЧТА",V(0,1.8f,-.5f),Cream,.035f);
                Add(root,all,"ПОЧТА","POST",SpotKind.Courier,places[i]+V(0,0,-1.7f),i);
            }
        }
    }
}
