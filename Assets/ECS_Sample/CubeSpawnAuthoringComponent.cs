using Unity.Entities;
using Unity.VisualScripting;
using UnityEngine;

// AuthoringComponent란? Baker가 있는 MonoBehaviour 컴포넌트를 의미
// Baker란? sub scene에 있는 entity component 를 갖춘 entity들에 대해 sub scene에서 런타임 씬으로 동작하게끔 해주는 시스템

// Baker를 통해 MonoBehaviour → ECS Component로 변환
// Baker: Scene의 GameObject를 Entity로 굽는(bake) 역할 
namespace ECS
{
    public class CubeSpawnAuthoringComponent : MonoBehaviour
    {
        public GameObject prefab;
        public float spawnRate;
    }

    class CubeSpawnerBaker : Baker<CubeSpawnAuthoringComponent>
    {
        public override void Bake(CubeSpawnAuthoringComponent authoring)
        {
            // Flag? => 상태를 결정짓는 비트값
            // 각 값에 따라 Entitiy가 GameObject화 되면서 붙는 Transform 컴포넌트가 달라짐
            // ex) None=안붙음 , Dynamic= LocalTransfromComp , WorldSpace = LocalToWorld 이런식으로 결정됨
            Entity entity = GetEntity(TransformUsageFlags.None);

            AddComponent(entity, new CubeSpawnerComponent
            {
                prefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic),
                spawnPos = authoring.transform.position,
                nextSpawnTime = 0.0f,
                spawnRate = authoring.spawnRate
            });        
        
        }
    }
}