using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public struct CharacterMoveDirection : IComponentData
{
	public float2 value;
}

public struct CharacterMoveSpeed : IComponentData
{
	public float value;
}

public class CharacterAuthoring : MonoBehaviour
{
	public float moveSpeed;

	public class Baker : Baker<CharacterAuthoring>
	{
		public override void Bake(CharacterAuthoring authoring)
		{
			Entity entity = GetEntity(TransformUsageFlags.Dynamic);
			AddComponent(entity, new CharacterMoveDirection());
			AddComponent(entity, new CharacterMoveSpeed
			{
				value = authoring.moveSpeed,
			});
		}
	}
}
