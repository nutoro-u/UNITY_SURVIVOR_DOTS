using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

public struct CharacterInitFlag : IComponentData, IEnableableComponent
{
}

public struct CharacterMoveDirection : IComponentData
{
	public float2 value;
}

public struct CharacterMoveSpeed : IComponentData
{
	public float value;
}

[MaterialProperty("_FacingDirection")]
public struct FacingDirectionOverride : IComponentData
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
			AddComponent<CharacterInitFlag>(entity);
			AddComponent(entity, new CharacterMoveDirection());
			AddComponent(entity, new CharacterMoveSpeed
			{
				value = authoring.moveSpeed,
			});
			AddComponent(entity, new FacingDirectionOverride
			{
				value = 1,
			});
		}
	}
}
