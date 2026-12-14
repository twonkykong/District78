using UnityEngine;
namespace District78
{
    [DefaultExecutionOrder(200)]
    public sealed class DistrictNavigationPresentation:MonoBehaviour
    {
        public DistrictGame game;
        void LateUpdate(){if(game)game.RenderNavigation();}
        void OnDestroy(){if(game)game.ReleaseNavigationMesh();}
    }
}
