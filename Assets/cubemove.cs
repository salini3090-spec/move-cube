using UnityEngine; // library

public class CubeMove : MonoBehaviour // class declation
{
	public float speed = 5f; // How the cube moves
    void Update() // runs again and again
	{
		cubeMovement();
	}

	void cubeMovement() 
	{
		float horizontalMovement = Input.GetAxis("Horizontal"); // user input

		float verticalMovement = Input.GetAxis("Vertical"); // user input

		Vector3 move = new Vector3(horizontalMovement, 0, verticalMovement); // move vector3 transform

		transform.Translate(move * speed * Time.deltaTime); // move the objecy = smooth movement
	}
}
