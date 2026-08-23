using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

partial struct CharacterMoveSystem : ISystem
{
	[BurstCompile]
	public void OnUpdate(ref SystemState state)
	{
		foreach(var (
			velocity,
			direction,
			speed) in SystemAPI.Query<
				RefRW<PhysicsVelocity>,
				RefRO<CharacterMoveDirection>,
				RefRO<CharacterMoveSpeed>>())
		{
			velocity.ValueRW.Linear = new float3(direction.ValueRO.value * speed.ValueRO.value, 0f);
		}
	}
}
