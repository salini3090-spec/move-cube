using UnityEngine;

public class CameraFollow : MonoBehaviour

{
	public Transform target;

	public Vector3 offset;

	void LateUpdate()

	{
		Debug.Log("Camera following player");

		transform.position = target.position + offset;
	}
}
  