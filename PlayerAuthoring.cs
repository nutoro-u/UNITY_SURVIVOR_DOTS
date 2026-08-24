using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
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

[MaterialProperty("_AnimationIndex")]
public struct AnimationIndexOverride : IComponentData
{
	public float value;
}

public enum PlayerAnimationIndex
{
	Movement = 0,
	Idle = 1,

	None = byte.MaxValue,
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
			AddComponent<AnimationIndexOverride>(entity);
		}
	}
}