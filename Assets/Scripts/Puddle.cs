using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puddle : MonoBehaviour {



	public int currentState = 0;

	public float transitionTime = 1f;

	public float[] states;


	private bool drinking = false;
	// Use this for initialization
	void Start () {
		Material mat = GetComponent<MeshRenderer>().material;
		mat.SetFloat("_Threshold", states[currentState]);
		GetComponent<MeshRenderer>().material = mat;
	}



	public void NextState() {
		if (currentState + 1 < states.Length) {
			currentState++;
			StartCoroutine(NextStateCo());
		}
	}

	IEnumerator NextStateCo() {
		drinking = true;
		Material mat = GetComponent<MeshRenderer>().material;
		float t = 0;


		while (t < transitionTime) {
			t += Time.deltaTime;
			float p = t / transitionTime;
			mat.SetFloat("_Threshold", Mathf.Lerp(states[currentState - 1], states[currentState], p));
			yield return null;
		}

		drinking = false;

		Game.instance.OnDrinkFinished();
	}

	public bool CanDrink() {
		if (currentState + 1 < states.Length && !drinking) {
			return true;
		}

		return false;
	}

	// Update is called once per frame
	void Update () {
		
	}
}
