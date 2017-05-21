using UnityEngine;
using System.Collections;

[RequireComponent(typeof(MeshRenderer))]
public class Grass : MonoBehaviour {

	public Material material;


	void OnTriggerEnter(Collider other) {
		StartCoroutine(OnShake());
	}


	IEnumerator OnShake() {
		var mr = GetComponent<MeshRenderer>();
		Material mat = new Material(mr.material);
		float speedUp = 10;
		mat.SetFloat("_SpeedUp", speedUp);
		mr.material = mat;
		yield return new WaitForSeconds(1f);
		mr.material = material;

	}

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
