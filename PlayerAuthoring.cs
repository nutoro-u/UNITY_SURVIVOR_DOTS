using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct PlayerInputData : IComponentData
{
	public float2 inputDirection;
}

public struct CameraTarget : IComponentData
{
	public UnityObjectRef<Transform> cameraTransform;
}

public struct InitCameraTargetTag : IComponentData
{

}

public class PlayerAuthoring : MonoBehaviour
{
	public class Baker : Baker<PlayerAuthoring>
	{
		public override void Bake(PlayerAuthoring authoring)
		{
			Entity entity = GetEntity(TransformUsageFlags.Dynamic);
			AddComponent<PlayerInputData>(entity);
			AddComponent<InitCameraTargetTag>(entity);
			AddComponent<CameraTarget>(entity);
		}
	}
}