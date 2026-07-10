using UnityEngine; // library

public class cubeRotate : MonoBehaviour // class declation

{
	public float RotationSpeed = 50f; //How the cube rotate
	void Update() // runs again and again

	{
		cubeRotation();

	}
	void cubeRotation()

	{
		float horizontalRotation = Input.GetAxis("Horizontal"); // user input

		float verticalRotation = Input.GetAxis("Vertical"); // user input

		Vector3 rotate = new Vector3(horizontalRotation, 0, verticalRotation); // rotate vector3 transform

		transform.Rotate(rotate * RotationSpeed * Time.deltaTime); // rotate the object = smooth rotation
	}

}


