using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

[UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
partial struct PlayerInputSystem : ISystem
{
	public void OnUpdate(ref SystemState state)
	{
		float2 inputDirection = new float2(
			Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.A) ? -1f : 0f,
			Input.GetKey(KeyCode.W) ? 1f : Input.GetKey(KeyCode.S) ? -1f : 0f);

		inputDirection =
			(inputDirection.x != 0f || inputDirection.y != 0f) ? math.normalize(inputDirection) : float2.zero;

		Entity entity = SystemAPI.GetSingletonEntity<PlayerInputData>();
		state.EntityManager.SetComponentData(entity, new PlayerInputData
		{
			inputDirection = inputDirection,
		});
	}
}
