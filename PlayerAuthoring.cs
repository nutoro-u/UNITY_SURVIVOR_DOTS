using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct PlayerTag : IComponentData
{

}

public class PlayerAuthoring : MonoBehaviour
{
	public class Baker : Baker<PlayerAuthoring>
	{
		public override void Bake(PlayerAuthoring authoring)
		{
			Entity entity = GetEntity(TransformUsageFlags.Dynamic);
			AddComponent<PlayerTag>(entity);
		}
	}
}