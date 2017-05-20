using UnityEngine;
using System.Collections;

public class InputManager : MonoBehaviour {

	public GameObject dog;


	private Vector3 lastPosition;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {

		/*
		Vector3 pos = Vector3.zero;
		bool hasInput = false;
		if (Input.GetMouseButton (0)) {
			pos = Input.mousePosition;
			hasInput = true;
		}
		else if (Input.touchCount > 0) {
			pos = Input.GetTouch(0).position;
			hasInput = true;
		}

		if (hasInput) {
			RaycastHit hit;

			int mask = 1 << LayerMask.NameToLayer("terrain");
			Ray ray = Camera.main.ScreenPointToRay(pos);
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask)) {
				dog.GetComponent<Dog2>().SetTarget(hit.point);
			}
		}
		*/


		if (Input.mousePresent) {
			if (Input.GetMouseButton (0)) {
				RaycastHit hit;

				int mask = 1 << LayerMask.NameToLayer("Terrain");
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask)) {
					dog.GetComponent<Dog2>().SetTarget(hit.point);
				}
			}
				
		}
		else if (Input.touchCount > 0) {
			var touch = Input.GetTouch(0);
			dog.GetComponent<Dog2>().OnInput(new Vector3(-touch.deltaPosition.y, 0, touch.deltaPosition.x) );

			if (touch.phase == TouchPhase.Ended) {
				dog.GetComponent<Dog2>().OnTouchEnded();
			}
		}

	}
}
