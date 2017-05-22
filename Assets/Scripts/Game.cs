using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Kino;
using UnityStandardAssets.ImageEffects;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour {

	enum State {
		START,
		WALKING,
		SLEEPING,
		BARK,
		DIG,
		DRINK,
		DEAD
	}

	public static Game instance;

	public GameObject dog;

	public GameObject progressBars;

	public RectTransform happinessProgressbar;
	public RectTransform hungerProgressbar;
	public RectTransform tirednessProgressbar;

	public Button sleep;
	public Button bark;
	public Button dig;
	public Button drink;
	public Button next;
	public Button replay;
	public Button quit;
	public Text died;

	public GameObject titleScreen;
	public Button play;

	public GameObject canvas;
	public GameObject worldCanvas;

	public Texture nightTimeTexture;

	public BezierCurve bezier;
	public float deathTime = 2f;

	private State state = State.START;
	private GameObject puddle;
	private Camera camera;

	public ParticleSystem rain;
	public ParticleSystem ripples;

	public bool isRaining = false;

	private bool rainingCache = false;

	private float gameTime = 0f;

	private float lastDistantBarkTime = 0f;
	private float lastBark = 0f;


	public GameObject notifications;
	public GameObject notificatonPrefab;

	public GameObject endScreen;
	public GameObject summaryScreen;

	private Button[] buttons;
	private bool[] areas;

	public bool isNight = false;

	void Awake() {

		buttons = new Button[4] {sleep, bark, dig, drink};
		areas = new bool[4] {false, false, false, false};

		instance = this;
		camera = Camera.main;
		lastDistantBarkTime = Time.realtimeSinceStartup;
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

		next.onClick.AddListener(() => {
			endScreen.SetActive(false);
			summaryScreen.SetActive(true);
		});

		replay.onClick.AddListener(() => {
			camera.GetComponent<AmbientSound>().Stop();
			SceneManager.LoadScene(0);
		});

		bark.onClick.AddListener( () => {
			state = State.BARK;
			worldCanvas.gameObject.SetActive(false);
			dog.GetComponent<Dog2>().OnBark();

			if (Time.realtimeSinceStartup < lastDistantBarkTime + GlobalSettings.instance.timeForBarkAnswer && lastBark < lastDistantBarkTime) {
				GlobalSettings.instance.currentHappiness = Mathf.Min(1f, GlobalSettings.instance.currentHappiness + GlobalSettings.instance.barkWithAnswerRenewPercent);
				AddNotification("Czuję się lepiej");
			}
			else {
				GlobalSettings.instance.currentHappiness = Mathf.Min(1f, GlobalSettings.instance.currentHappiness + GlobalSettings.instance.barkNoAnswerRenewPercent);
				AddNotification("Nikt nie odpowiedział");
			}

			lastBark = Time.realtimeSinceStartup;
		});


		dig.onClick.AddListener( () => {
			OnDig();
		});

		play.onClick.AddListener( () => {
			titleScreen.SetActive(false);
			Destroy(camera.GetComponent<BlurOptimized>());
			progressBars.SetActive(true);
			Destroy(camera.transform.GetChild(0).gameObject);
			camera.cullingMask += 1 << LayerMask.NameToLayer("Dog");
			state = State.WALKING;
		});

		quit.onClick.AddListener( () => {
			Application.Quit();
		});
	}


	void OnDig() {
		if (state == State.WALKING) {
			state = State.DIG;
			worldCanvas.gameObject.SetActive(false);
			dog.GetComponent<Dog2>().Dig();

			GlobalSettings.instance.currentTiredness = Mathf.Max(GlobalSettings.instance.currentTiredness - GlobalSettings.instance.digEnergyCost, 0);
		}
	}

	public void OnBarkFinished() {
		if (state == State.BARK) {
			state = State.WALKING;
			worldCanvas.gameObject.SetActive(true);




		}
	}	

	public void OnDigFinished() {
		if (state == State.DIG) {


			if (Random.value <= GlobalSettings.instance.boneChance) {
				AddNotification("Znalazłem kość");
				dog.GetComponent<Dog2>().Eat();
			}
			else {
				AddNotification("Nic tu nie ma");
				dog.GetComponent<Dog2>().Nothing();
			}
		}
	}

	public void OnEatFinished() {
		if (state == State.DIG) {
			state = State.WALKING;
			worldCanvas.gameObject.SetActive(true);

			GlobalSettings.instance.currentHunger = Mathf.Min(1f, GlobalSettings.instance.currentHunger + GlobalSettings.instance.boneRenewPercent);
		}
	}

	public void OnNothingFinished() {
		if (state == State.DIG) {
			state = State.WALKING;
			worldCanvas.gameObject.SetActive(true);


		}
		
	}

	void Drink() {
		if (state == State.WALKING) {
			state = State.DRINK;
			puddle.GetComponent<Puddle>().NextState();

			worldCanvas.SetActive(false);
			GlobalSettings.instance.currentHunger = Mathf.Min(1f, GlobalSettings.instance.currentHunger + 0.2f);
		}
	}

	public void OnDrinkFinished() {
		if (state == State.DRINK) {
			state = State.WALKING;
			worldCanvas.SetActive(true);

			AddNotification("Czuję się lepiej");
		}
	}

	void Sleep() {
		if (state == State.WALKING) {
			state = State.SLEEPING;
			StartCoroutine(SleepCo());
		}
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


		yield return new WaitForSeconds(5f);

		vignette.HideAnimate();

		yield return new WaitForSeconds(vignette.animationTime);

		if (canvas) {
			canvas.SetActive(true);
		}

		if (worldCanvas) {
			worldCanvas.SetActive(true);
		}


		dog.GetComponent<Dog2>().WakeUp();
		GlobalSettings.instance.currentTiredness = Mathf.Min(1f, GlobalSettings.instance.currentTiredness + GlobalSettings.instance.sleepRenewPercent);

	


	}

	public void OnSleepFinished() {
		if (state == State.SLEEPING) {
			state = State.WALKING;
			AddNotification("Czuję się lepiej");
		}
	}

	public void OnMoved(float time) {
		var g = GlobalSettings.instance;
		float lastValue = g.currentTiredness;
		g.currentTiredness = Mathf.Max(0, (g.currentTiredness * g.tirednessTime - time) / g.tirednessTime);
		if (lastValue >= 0.25f && g.currentTiredness < 0.25f) {
			AddNotification("Jestem bardzo zmęczony");
		}

		if (tirednessProgressbar.gameObject.activeInHierarchy) {
			tirednessProgressbar.GetComponent<Progress>().Animate();
		}
	}



	float t = 0f;
	// Update is called once per frame
	void Update () {


		if (state == State.START) {
			return;
		}
		var g = GlobalSettings.instance;
		g.currentHappiness = Mathf.Max(0, (g.currentHappiness * g.happinessTime - Time.deltaTime) / g.happinessTime);
		g.currentHunger = Mathf.Max(0,  (g.currentHunger * g.hungerTime - Time.deltaTime) / g.hungerTime);


		UpdateProgressBars();


		if (state == State.WALKING) {
			UpdateInput();
		}


		if (g.currentHunger <= 0 || g.currentHappiness <= 0 || g.currentTiredness <= 0) {
			Die();
		}



		gameTime += Time.deltaTime;
		if (gameTime >= GlobalSettings.instance.rainStartTime && gameTime < GlobalSettings.instance.rainEndTime && !isRaining) {
			isRaining = true;
			StartCoroutine(RainCo());

		}

		if (gameTime >= GlobalSettings.instance.nightTime && !isNight) {
			isNight = true;
			StartCoroutine(NightCo());

		}

		if (gameTime >= GlobalSettings.instance.rainEndTime && isRaining) {
			isRaining = false;
			StartCoroutine(RainEndCo());
		}


		UpdateBarks();
		UpdateButtons();
	}


	void UpdateButtons() {


		bool buttonFound = false;
		for (int i = 0; i < areas.Length; ++i) {
			if (!buttonFound && areas[i]) {
				if (!buttons[i].gameObject.activeSelf) {
					buttons[i].gameObject.SetActive(true);
				}
				buttonFound = true;
			}
			else {
				buttons[i].gameObject.SetActive(false);
			}
		}
	}


	void UpdateBarks() {
		if (lastDistantBarkTime + GlobalSettings.instance.distantBarkTime < Time.realtimeSinceStartup) {
			lastDistantBarkTime = Time.realtimeSinceStartup;
			FMODUnity.RuntimeManager.PlayOneShot("event:/SFX/Atmo/distBurking", Vector3.zero);
			AddNotification("Słyszałem szczekanie");
		}
	}

	IEnumerator NightCo() {
		float t = 0f;
		float time = 30f;

		while (t < time) {
			t += Time.deltaTime;

			float p = Mathf.Min(1f, t / time);

			camera.GetComponent<AmplifyColorEffect>().BlendAmount = p;

			yield return null;
		}
	}

	IEnumerator RainCo() {
		float t = 0f;
		float time = 30f;

		rain.gameObject.SetActive(true);
		var e1 = rain.emission;
		var r1 = e1.rateOverTime;
		r1.constant = 0f;
		e1.rateOverTime = r1;


		var e2 = ripples.emission;
		var r2 = e2.rateOverTime;
		r2.constant = 0f;
		e2.rateOverTime = r1;


		while (t < time) {
			t += Time.deltaTime;

			float p = Mathf.Min(1f, t / time);

			camera.GetComponent<AmplifyColorEffect>().BlendAmount = 1 - p;
			r1 = e1.rateOverTime;
			r1.constant = p * 200;
			e1.rateOverTime = r1;

			r2 = e2.rateOverTime;
			r2.constant = p * 50;
			e2.rateOverTime = r2;


			var sound = camera.GetComponent<AmbientSound>();
			sound.bInt = p;
			sound.rInt = p;
			yield return null;

		}


		camera.GetComponent<AmplifyColorEffect>().LutBlendTexture = nightTimeTexture;

	}

	IEnumerator RainEndCo() {
		float t = 0f;
		float time = 30f;


		var e1 = rain.emission;

		var e2 = ripples.emission;


		while (t < time) {
			t += Time.deltaTime;

			float p = 1 - Mathf.Min(1f, t / time);

			var r1 = e1.rateOverTime;
			r1.constant = p * 200;
			e1.rateOverTime = r1;

			var r2 = e2.rateOverTime;
			r2.constant = p * 50;
			e2.rateOverTime = r2;


			var sound = camera.GetComponent<AmbientSound>();
			sound.bInt = p;
			sound.rInt = p;
			yield return null;

		}


		rain.gameObject.SetActive(false);

	}

	void Die() {
		if (state != State.DEAD) {
			state = State.DEAD;

			endScreen.SetActive(true);
			dog.GetComponent<Dog2>().Die();
			StartCoroutine(DieCo());
		}
	}


	IEnumerator DieCo() {

		progressBars.SetActive(false);
		worldCanvas.SetActive(false);
		
		float t = 0f;
		bezier.points[1].position = dog.transform.position ;


		while (t < deathTime) {
			camera.transform.position = bezier.GetPointAt(t / (1.75f * deathTime ) );

			t += Time.deltaTime;

			camera.GetComponent<Vignette>().middle = camera.WorldToViewportPoint(dog.transform.position);
			camera.GetComponent<Vignette>().intensity = t / (2 * deathTime);

			yield return null;
		}

		yield return new WaitForSeconds(2f);

		replay.gameObject.SetActive(true);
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
		areas[0] = value;
	}

	public void OnBarkTrigger(bool value) {
		areas[1] = value;
	}

	public void OnDigTrigger(bool value) {
		areas[2] = value;
	}

	public void OnPuddleTrigger(bool value, GameObject puddle) {
		areas[3] = value;
		this.puddle = puddle;
	}




	void ActivateButton(Button button, bool value) {
		drink.gameObject.SetActive(false);
		dig.gameObject.SetActive(false);
		sleep.gameObject.SetActive(false);
		bark.gameObject.SetActive(false);


		button.gameObject.SetActive(value);

	}


	void AddNotification(string text) {
		GameObject not = Instantiate(notificatonPrefab);
		not.GetComponent<Text>().text = text;

		not.transform.SetParent(notifications.transform, false);
	}
}
