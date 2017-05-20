using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuddleTrigger : MonoBehaviour {

	public Puddle puddle;

	void OnTriggerEnter(Collider other) {

		if (puddle.CanDrink()) {
			Game.instance.OnPuddleTrigger(true, transform.parent.gameObject);
		}
	}

	void OnTriggerStay(Collider other) {
		if (puddle.CanDrink()) {
			Game.instance.OnPuddleTrigger(true, transform.parent.gameObject);
		}
		else {
			Game.instance.OnPuddleTrigger(false, transform.parent.gameObject);
		}
	}

	void OnTriggerExit(Collider other) {
		Game.instance.OnPuddleTrigger(false, null);
	}
}
