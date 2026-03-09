using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;
using ECS;

namespace ECS
{
    [BurstCompile]
    public partial struct CubeSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            EntityManager entityManager = state.EntityManager;

            NativeArray<Entity> entities = entityManager.GetAllEntities(Allocator.Temp);

            foreach (Entity entity in entities)
            {
                if (entityManager.HasComponent<CubeComponent>(entity))
                {
                    CubeComponent cube = entityManager.GetComponentData<CubeComponent>(entity);
                    LocalTransform local = entityManager.GetComponentData<LocalTransform>(entity);

                    float3 moveDir = cube.moveDir * SystemAPI.Time.DeltaTime * cube.moveSpeed;

                    local.Position = local.Position + moveDir;
                    entityManager.SetComponentData<LocalTransform>(entity, local);

                    if (cube.moveSpeed > 0)
                    {
                        cube.moveSpeed -= 1 * SystemAPI.Time.DeltaTime;
                    }

                    else
                    {
                        cube.moveSpeed = 0f;

                    }

                    entityManager.SetComponentData<CubeComponent>(entity, cube);

                }
            }
        }

    }

}

// 이게 맞는 방법인가본데?
//[BurstCompile]
//public void OnUpdate(ref SystemState state)
//{
//    float deltaTime = SystemAPI.Time.DeltaTime;

//    foreach (var (cube, transform) in
//        SystemAPI.Query<RefRW<CubeComponent>, RefRW<LocalTransform>>())
//    {
//        // 이동
//        transform.ValueRW.Position += cube.ValueRO.moveDir
//            * deltaTime
//            * cube.ValueRO.moveSpeed;

//        // 감속
//        if (cube.ValueRO.moveSpeed > 0)
//        {
//            cube.ValueRW.moveSpeed -= 1f * deltaTime;
//        }
//        else
//        {
//            cube.ValueRW.moveSpeed = 0f;
//        }
//    }
//}