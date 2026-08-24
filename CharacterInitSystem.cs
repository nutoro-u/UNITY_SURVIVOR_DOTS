using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;

[UpdateInGroup(typeof(InitializationSystemGroup))]
partial struct CharacterInitSystem : ISystem
{
	[BurstCompile]
	public void OnUpdate(ref SystemState state)
	{
		foreach(var (
			physicsMass,
			characterInitFlag) in SystemAPI.Query<
				RefRW<PhysicsMass>,
				EnabledRefRW<CharacterInitFlag>>())
		{
			physicsMass.ValueRW.InverseInertia = float3.zero;
			characterInitFlag.ValueRW = false;
		}
	}
}
