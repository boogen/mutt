using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Progress : MonoBehaviour {

	public GameObject image;
	public bool animating = false;
	IEnumerator anim = null;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	public void Animate() {
		animating = true;

		if (anim == null) {
			anim = Animation();
			StartCoroutine(anim);
		}
	}

	void LateUpdate() {
		animating = false;
	}


	IEnumerator Animation() {
		var img = image.GetComponent<Image>();
		float t = img.material.GetFloat("_Alpha") * 0.25f;




		while (t <= 0.25f) {
			t += Time.deltaTime;
			img.material.SetFloat("_Alpha", Mathf.Min(1, t / 0.25f));

			img.material.SetTextureOffset("_MainTex", new Vector2(t, 0));
			yield return null;
		}


		while (animating) {
			t += Time.deltaTime;
			img.material.SetTextureOffset("_MainTex", new Vector2(t, 0));
			yield return null;
		}


		float finish = 0f;
		while (finish <= 0.25f) {
			finish += Time.deltaTime;
			t += Time.deltaTime;

			img.material.SetFloat("_Alpha", Mathf.Max(0, 1 -  finish / 0.25f));

			img.material.SetTextureOffset("_MainTex", new Vector2(t, 0));
			yield return null;
		}

		anim = null;
	}


	public void OnSleep() {
		if (anim != null) {
			StopCoroutine(anim);
			anim = null;
			image.GetComponent<Image>().material.SetFloat("_Alpha", 0);
		}
	}
}
