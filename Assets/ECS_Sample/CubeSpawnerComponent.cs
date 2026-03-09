using Unity.Entities;
using Unity.Mathematics;

// IComponentData 는 결국 entity를 구성하기 위한 기초 단위

namespace ECS
{
    public struct CubeSpawnerComponent : IComponentData
    {
        public Entity prefab;
        public float3 spawnPos;
        public float spawnRate;
        public float nextSpawnTime;
    }
}