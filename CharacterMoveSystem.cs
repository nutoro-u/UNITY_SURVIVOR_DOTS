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
		foreach (var (
			velocity,
			facingDirection,
			direction,
			speed,
			entity) in SystemAPI.Query<
				RefRW<PhysicsVelocity>,
				RefRW<FacingDirectionOverride>,
				RefRW<CharacterMoveDirection>,
				RefRO<CharacterMoveSpeed>>().WithEntityAccess())
		{
			if (SystemAPI.TryGetComponent(entity, out PlayerInputData playerInputData))
				direction.ValueRW.value = playerInputData.inputDirection;

			float2 speed2d = direction.ValueRO.value * speed.ValueRO.value;
			velocity.ValueRW.Linear = new float3(speed2d, 0f);

			if(math.abs(speed2d.x) > 0.15f)
				facingDirection.ValueRW.value = math.sign(speed2d.x);

			if(SystemAPI.HasComponent<PlayerInputData>(entity))
			{
				var animationIndexOverride = SystemAPI.GetComponentRW<AnimationIndexOverride>(entity);
				var animationType = math.lengthsq(speed2d) > float.Epsilon ? PlayerAnimationIndex.Movement : PlayerAnimationIndex.Idle;
				animationIndexOverride.ValueRW.value = (float)animationType;
			}
		}
	}
}
