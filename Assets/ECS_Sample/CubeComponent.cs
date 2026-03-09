using Unity.Entities;
using Unity.Mathematics;

namespace ECS
{

    public struct CubeComponent : IComponentData
    {
        public float3 moveDir;
        public float moveSpeed;
    }
}