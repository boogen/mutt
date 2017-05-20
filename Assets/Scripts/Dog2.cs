using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Dog2 : MonoBehaviour {

	public float speed = 1f;
	public float rotationSpeed = 1f;
	public GameObject mesh;

	Rigidbody rigidbody;
	Vector3 target = Vector3.zero;
	bool targetSet = false;

	private Vector3 inputAcceleration;
	private Vector3 velocity = Vector3.zero;

	public UParticleSystem chainSystem;

	public void SetTarget(Vector3 target) {
		this.target = target;
		targetSet = true;
		rigidbody.useGravity = true;
	}
	// Use this for initialization
	void Start () {
		this.rigidbody = GetComponent<Rigidbody>();
		rigidbody.useGravity = false;
	}

	public void Sleep() {
		Stop();
	}


	public void WakeUp() {
		
	}


	// Update is called once per frame
	void Update () {


		if (Input.mousePresent) {
			if (targetSet) {
				Vector3 diff = target - transform.position;
				diff.y = 0;
				float distance = diff.magnitude;

				var diffFromDogHouse = new Vector3(transform.position.x - chainSystem.CableStart.position.x, 0f, transform.position.z - chainSystem.CableStart.position.z);

				if (distance > 0.1f ) {
					diff.Normalize();
					Vector3 newVelocity = diff * speed;

					float d = (diffFromDogHouse + newVelocity * Time.deltaTime).magnitude;
					float dd = diffFromDogHouse.magnitude;
					if ( d < chainSystem.CableLength + 1f || d < dd) {
						Vector3 velocityChange = newVelocity - rigidbody.velocity;
						velocityChange.y = 0;
			
						rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);

						diff.y = 0;
						Rotate(diff.normalized);

						AnimatorRun();


						Game.instance.OnMoved(Time.deltaTime);
					}
					else {
						Stop();
					}

				}
				else {
					Stop();
				}

			}
		}
		else {


			if (inputAcceleration.magnitude + velocity.magnitude >  0) {
				velocity += inputAcceleration;
				velocity = Vector3.ClampMagnitude(velocity, speed);
				rigidbody.useGravity = true;


				if (velocity.magnitude > 0.1f) {

					Vector3 velocityChange = velocity - rigidbody.velocity;
					velocityChange.y = 0;
					rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);

					velocity.y = 0;
					Rotate(velocity.normalized);
					AnimatorRun();
				}
				else {
					Stop();
				}
			}
			else {
				
				GetComponent<Animator>().SetBool("Running", false);
				rigidbody.useGravity = false;
			}
		}
			
	}

	void AnimatorRun() {
		GetComponent<Animator>().SetBool("Running", true);
		GetComponent<Animator>().speed = Mathf.Clamp(rigidbody.velocity.magnitude / speed, 0.5f, 1f);
	}

	void Rotate(Vector3 forward) {
		RaycastHit hit;
		int mask = 1 << LayerMask.NameToLayer("Terrain");
		if (Physics.Raycast(this.transform.position, Vector3.down, out hit, 3f, mask)) {
			velocity.y = 0;

			var right = Vector3.Cross(hit.normal, forward);
			var myForward = Vector3.Cross(right, hit.normal);
			var targetRotation = Quaternion.LookRotation(myForward, hit.normal);
			rigidbody.rotation = Quaternion.Slerp(rigidbody.rotation, targetRotation, Time.deltaTime * rotationSpeed);
		}

	}

	void Stop() {
		velocity = Vector3.zero;
		rigidbody.AddForce(-rigidbody.velocity, ForceMode.VelocityChange);
		rigidbody.angularVelocity = Vector3.zero;
		targetSet = false;
		GetComponent<Animator>().SetBool("Running", false);
		rigidbody.useGravity = false;
	}



	void OnCollisionEnter(Collision collision) {
		if (collision.gameObject.tag == "rock") {
			OnDamage();
		}
	}

	void OnTriggerEnter(Collider collider) {
		if (collider.gameObject.tag == "bearAttack") {
			OnDamage();
		}
	}

	void OnDamage() {
		StartCoroutine(DamageCo());
	}

	IEnumerator DamageCo() {
		for (int i = 0; i < 10; ++i) {
			mesh.SetActive(false);
			yield return new WaitForSeconds(0.1f);
			mesh.SetActive(true);
			yield return new WaitForSeconds(0.1f);
		}

	}

	public void OnInput(Vector3 dv) {
		inputAcceleration = dv;
		inputAcceleration *= 0.15f;
	}

	public void OnTouchEnded() {
		velocity = Vector3.zero;
		rigidbody.AddForce(-rigidbody.velocity, ForceMode.VelocityChange);
	}
}
