using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BarkTrigger : MonoBehaviour {

	void OnTriggerEnter(Collider other) {
		Game.instance.OnBarkTrigger(true);
	}

	void OnTriggerExit(Collider other) {
		Game.instance.OnBarkTrigger(false);
	}
}
