using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalSettings : MonoBehaviour {
	public static GlobalSettings instance;


	public float happinessTime = 300f;
	public float hungerTime = 300f;
	public float tirednessTime = 300f;

	public float sleepRenewPercent = 0.5f;
	public float boneRenewPercent = 0.25f;
	public float barkNoAnswerRenewPercent = 0.05f;
	public float barkWithAnswerRenewPercent = 0.4f;


	public float distantBarkTime = 5f;
	public float timeForBarkAnswer = 5f;

	public float boneChance = 0.5f;

	public float digEnergyCost = 0.1f;

	public float currentHappiness = 1f;
	public float currentHunger = 1f;
	public float currentTiredness = 1f;


	public float rainStartTime = 45f;
	public float nightTime = 120f;

	public float rainEndTime = 120f;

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
