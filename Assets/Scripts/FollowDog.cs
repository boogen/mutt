using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowDog : MonoBehaviour {

	public Vector3 offset = new Vector3(0f, 0f, 0f);

	public GameObject dog;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		transform.position = dog.transform.position + offset;
	}
}
