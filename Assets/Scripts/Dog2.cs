using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Dog2 : MonoBehaviour {

	public float walkSpeed = 3f;
	public float runSpeed = 6f;
	public float speed = 1f;
	public float rotationSpeed = 1f;
	public GameObject mesh;
	public GameObject digDust;

	Rigidbody rigidbody;
	Vector3 target = Vector3.zero;
	bool targetSet = false;

	private Vector3 inputAcceleration;
	private Vector3 velocity = Vector3.zero;

	public UParticleSystem chainSystem;


	public Animator animator;

	public void SetTarget(Vector3 target) {
		var v1 = (this.target - transform.position).normalized;
		var v2 = (target - transform.position).normalized;
		float cross = Mathf.Abs(v1.x * v2.z - v1.z * v2.x);

	

		if (!targetSet || cross >= 0.2f) {
			OnMoveStart();
		}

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

		animator.SetTrigger("Sleep");
	}

	public void Die() {
		animator.SetTrigger("Sleep");
	}

	public void WakeUp() {
		animator.SetTrigger("WakeUp");
	}


	public void Dig() {
		Stop();

		StartCoroutine(DigCo());
		animator.SetTrigger("Dig");

	}

	IEnumerator DigCo() {
		yield return new WaitForSeconds(0.5f);
		FMODUnity.RuntimeManager.PlayOneShot("event:/SFX/Dog/Dig", transform.position);
		digDust.SetActive(true);
	}

	public void Eat() {
		digDust.SetActive(false);
		Debug.Log("EAT");
		animator.SetTrigger("Eat");
	}

	public void Nothing() {
		digDust.SetActive(false);
		Debug.Log("NOTHING");
		animator.SetTrigger("Nothing");
	}


	// Update is called once per frame
	void Update () {

		float p = Mathf.Max(0f, (GlobalSettings.instance.currentTiredness - 0.25f) / 0.75f);
		if (p <= 0.1f) {
			p = 0f;
		}
		speed = walkSpeed + (runSpeed - walkSpeed) * p;
		animator.SetFloat("RunBlend", p);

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
				
				animator.SetBool("Run", false);
				rigidbody.useGravity = false;
			}
		}
			
	}

	public void OnBark() {
		Stop();
		animator.SetTrigger("Bark");


		StartCoroutine(BarkCo());


	}

	IEnumerator BarkCo() {
		yield return new WaitForSeconds(1.75f);
		FMODUnity.RuntimeManager.PlayOneShot("event:/SFX/Dog/Burk", transform.position);
	}
		


	void OnMoveStart() {
		FMODUnity.RuntimeManager.PlayOneShot("event:/SFX/Dog/Chain", transform.position);
	}

	void AnimatorRun() {
		if (true || rigidbody.velocity.magnitude >= 0.5f) {
			animator.SetBool("Run", true);
			animator.speed = Mathf.Clamp(rigidbody.velocity.magnitude / speed, 0.5f, 1f);
		}
		else {
			animator.SetBool("Run", false);
		}
	}

	void Rotate(Vector3 forward) {
		RaycastHit hit;
		int mask = 1 << LayerMask.NameToLayer("Terrain");
		if (Physics.Raycast(this.transform.position + new Vector3(0, 0.1f, 0), Vector3.down, out hit, 3f, mask)) {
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
		animator.SetBool("Run", false);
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
