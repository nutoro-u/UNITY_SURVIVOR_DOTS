using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

partial struct PlayerInputSystem : ISystem
{
	[BurstCompile]
	public void OnUpdate(ref SystemState state)
	{
		foreach (RefRW<CharacterMoveDirection> direction in SystemAPI.Query<RefRW<CharacterMoveDirection>>().WithAll<PlayerTag>())
		{
			direction.ValueRW.value.y = Input.GetKey(KeyCode.W) ? 1f : Input.GetKey(KeyCode.S) ? -1f : 0f;
			direction.ValueRW.value.x = Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.A) ? -1f : 0f;

			direction.ValueRW.value = 
				(direction.ValueRO.value.x != 0f || direction.ValueRO.value.y != 0f) ? math.normalize(direction.ValueRO.value) : float2.zero;
		}
	}
}
