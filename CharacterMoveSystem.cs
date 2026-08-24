using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

partial struct CharacterMoveSystem : ISystem
{
	[BurstCompile]
	public void OnUpdate(ref SystemState state)
	{
		foreach ((
			RefRW<PhysicsVelocity> velocity,
			RefRW<CharacterMoveDirection> direction,
			RefRO<CharacterMoveSpeed> speed,
			Entity entity) in SystemAPI.Query<
				RefRW<PhysicsVelocity>,
				RefRW<CharacterMoveDirection>,
				RefRO<CharacterMoveSpeed>>().WithEntityAccess())
		{
			if (SystemAPI.TryGetComponent(entity, out PlayerInputData playerInputData))
				direction.ValueRW.value = playerInputData.inputDirection;

			velocity.ValueRW.Linear = new float3(direction.ValueRO.value * speed.ValueRO.value, 0f);
		}
	}
}
