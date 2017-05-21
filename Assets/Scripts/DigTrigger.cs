using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DigTrigger : MonoBehaviour {

	void OnTriggerEnter(Collider other) {
		Game.instance.OnDigTrigger(true);
	}

	void OnTriggerExit(Collider other) {
		Game.instance.OnDigTrigger(false);
	}
}
