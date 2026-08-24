using Unity.Entities;
using Unity.Transforms;

[UpdateAfter(typeof(TransformSystemGroup))]
partial struct CameraMoveSystem : ISystem
{
	public void OnUpdate(ref SystemState state)
	{
		foreach (var (
			localToWorld, 
			cameraTarget) in SystemAPI.Query<
				LocalToWorld, 
				CameraTarget>().WithAll<
					PlayerInputData>().
			WithNone<InitCameraTargetTag>())
		{
			cameraTarget.cameraTransform.Value.position = localToWorld.Position;
		}
	}
}
