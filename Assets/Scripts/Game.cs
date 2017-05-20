using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kino;

public class Game : MonoBehaviour {

	enum State {
		WALKING,
		SLEEPING
	}

	public static Game instance;

	public GameObject dog;

	public RectTransform happinessProgressbar;
	public RectTransform hungerProgressbar;
	public RectTransform tirednessProgressbar;

	public Button sleep;
	public Button bark;
	public Button dig;
	public Button drink;

	public GameObject canvas;
	public GameObject worldCanvas;


	private State state = State.WALKING;
	private GameObject puddle;

	void Awake() {
		instance = this;
	}

	// Use this for initialization
	void Start () {
		sleep.onClick.AddListener( () => {
			Sleep();
			Camera.main.GetComponent<Vignette>().ShowAnimate();
		});


		drink.onClick.AddListener( () => {
			Drink();
		});
	}


	void Drink() {
		puddle.GetComponent<Puddle>().NextState();

		GlobalSettings.instance.currentHunger = Mathf.Min(1f, GlobalSettings.instance.currentHunger + 0.2f);
	}

	void Sleep() {
		state = State.SLEEPING;
		StartCoroutine(SleepCo());
	}

	IEnumerator SleepCo() {
		dog.GetComponent<Dog2>().Sleep();

		if (canvas) {
			canvas.SetActive(false);
		}

		if (worldCanvas) {
			worldCanvas.SetActive(false);
		}

		tirednessProgressbar.GetComponent<Progress>().OnSleep();

		var vignette = Camera.main.GetComponent<Vignette>();
		vignette.middle = Camera.main.WorldToViewportPoint(dog.transform.position);
		vignette.ShowAnimate();

		yield return new WaitForSeconds(vignette.animationTime);


		yield return new WaitForSeconds(2f);

		vignette.HideAnimate();

		yield return new WaitForSeconds(vignette.animationTime);

		if (canvas) {
			canvas.SetActive(true);
		}

		if (worldCanvas) {
			worldCanvas.SetActive(true);
		}


		dog.GetComponent<Dog2>().WakeUp();
		GlobalSettings.instance.currentTiredness = Mathf.Min(1f, GlobalSettings.instance.currentTiredness + 0.05f);

		state = State.WALKING;
	}

	public void OnMoved(float time) {
		var g = GlobalSettings.instance;
		g.currentTiredness = Mathf.Max(0, (g.currentTiredness * g.tirednessTime - time) / g.tirednessTime);

		if (tirednessProgressbar.gameObject.activeInHierarchy) {
			tirednessProgressbar.GetComponent<Progress>().Animate();
		}
	}
	
	// Update is called once per frame
	void Update () {
		var g = GlobalSettings.instance;
		g.currentHappiness = Mathf.Max(0, (g.currentHappiness * g.happinessTime - Time.deltaTime) / g.happinessTime);
		g.currentHunger = Mathf.Max(0,  (g.currentHunger * g.hungerTime - Time.deltaTime) / g.hungerTime);


		UpdateProgressBars();


		if (state == State.WALKING) {
			UpdateInput();
		}

	}



	void UpdateInput() {

		if (Input.GetMouseButton(0)) {
			PointerEventData ped = new PointerEventData(null);
			ped.position = Input.mousePosition;

			List<RaycastResult> results = new List<RaycastResult>();
			var raycaster = canvas.GetComponent<GraphicRaycaster>();
			raycaster.Raycast(ped, results);

			if (results.Count == 0) {

				worldCanvas.GetComponent<GraphicRaycaster>().Raycast(ped, results);

				if (results.Count == 0) {
					RaycastHit hit;

					int mask = 1 << LayerMask.NameToLayer("Terrain");
					Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
					if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask)) {
						dog.GetComponent<Dog2>().SetTarget(hit.point);
					}
				}
			}
		}
	}


	void UpdateProgressBars() {
		var g = GlobalSettings.instance;
		var happyAnchor = happinessProgressbar.anchorMax;
		happyAnchor.x = g.currentHappiness;
		happinessProgressbar.anchorMax = happyAnchor;

		var hungerAnchor = hungerProgressbar.anchorMax;
		hungerAnchor.x = g.currentHunger;
		hungerProgressbar.anchorMax = hungerAnchor;

		var tiredAnchor = tirednessProgressbar.anchorMax;
		tiredAnchor.x = g.currentTiredness;
		tirednessProgressbar.anchorMax = tiredAnchor;
	}



	public void OnSleepTrigger(bool value) {
		sleep.gameObject.SetActive(value);

	}


	public void OnPuddleTrigger(bool value, GameObject puddle) {
		drink.gameObject.SetActive(value);
		this.puddle = puddle;
	}

	public void OnBarkTrigger(bool value) {
		bark.gameObject.SetActive(value);
	}
}
