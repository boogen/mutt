using UnityEngine;
using System.Collections;

public class Dog : MonoBehaviour {

	public float speed = 1.5f;
	Vector3 target;

	Vector3 LeftUp = new Vector3(-1, 1, 0);
	// Use this for initialization
	void Start () {
		target = transform.position;
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetMouseButton(0)) {
			target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			target.z = transform.position.z;

		}

		float diff = (target - transform.position).magnitude;
		float angle = Utils.angle(target - transform.position);
		if (diff > 0.01) {
			transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

		}

		GetComponent<Animal>().velocity = target - transform.position;

	}
}
