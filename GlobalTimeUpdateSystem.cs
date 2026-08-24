using Unity.Entities;
using UnityEngine;

partial struct GlobalTimeUpdateSystem : ISystem
{
	private static int globalTimeShaterPropertyId;

	public void OnCreate(ref SystemState state)
	{
		globalTimeShaterPropertyId = Shader.PropertyToID("_GlobalTime");
	}

	public void OnUpdate(ref SystemState state)
	{
		Shader.SetGlobalFloat(globalTimeShaterPropertyId, (float)SystemAPI.Time.ElapsedTime);
	}
}
