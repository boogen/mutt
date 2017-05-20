using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalSettings : MonoBehaviour {
	public static GlobalSettings instance;


	public float happinessTime = 300f;
	public float hungerTime = 300f;
	public float tirednessTime = 300f;


	public float currentHappiness = 1f;
	public float currentHunger = 1f;
	public float currentTiredness = 1f;

	void Awake() {
		instance = this;
	}

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
