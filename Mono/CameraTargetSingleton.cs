using UnityEngine;

public class CameraTargetSingleton : MonoBehaviour
{
	public static CameraTargetSingleton instance { get; private set; }

	private void Awake()
	{
		if(instance != null)
		{
			Destroy(gameObject);
			return;
		}

		instance = this;
	}
}
