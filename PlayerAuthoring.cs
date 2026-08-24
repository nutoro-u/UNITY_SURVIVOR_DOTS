using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct PlayerInputData : IComponentData
{
	public float2 inputDirection;
}

public class PlayerAuthoring : MonoBehaviour
{
	public class Baker : Baker<PlayerAuthoring>
	{
		public override void Bake(PlayerAuthoring authoring)
		{
			Entity entity = GetEntity(TransformUsageFlags.Dynamic);
			AddComponent<PlayerInputData>(entity);
		}
	}
}