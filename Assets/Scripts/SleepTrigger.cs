using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepTrigger : MonoBehaviour {

	

	void OnTriggerEnter(Collider other) {
		Game.instance.OnSleepTrigger(true);
	}

	void OnTriggerExit(Collider other) {
		Game.instance.OnSleepTrigger(false);
	}
}
