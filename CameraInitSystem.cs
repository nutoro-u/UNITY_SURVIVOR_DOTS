using Unity.Entities;
using UnityEngine;

[UpdateInGroup(typeof(InitializationSystemGroup))]
partial struct CameraInitSystem : ISystem
{
	public void OnCreate(ref SystemState state)
	{
		state.RequireForUpdate<InitCameraTargetTag>();
	}

	public void OnUpdate(ref SystemState state)
	{
		if (CameraTargetSingleton.instance == null)
			return;

		Transform cameraTargetTransform = CameraTargetSingleton.instance.transform;

		var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);
		foreach (var (
			cameraTarget, 
			entity) in SystemAPI.Query<
				RefRW<CameraTarget>>().WithAll<
					InitCameraTargetTag, 
					PlayerInputData>().WithEntityAccess())
		{
			cameraTarget.ValueRW.cameraTransform = cameraTargetTransform;
			ecb.RemoveComponent<InitCameraTargetTag>(entity);
		}

		ecb.Playback(state.EntityManager);
	}
}
