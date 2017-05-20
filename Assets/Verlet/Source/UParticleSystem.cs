using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Using Verlet Integration to solve constrains and velocity
// This iteration is working much better then my first try
// at making a rope with physics. I've tried to do the same
// but with a different approach and it didn't work out.
// This code is all from UE4 CableComponent.
// Converted it in C# to test within Unity, due slow pc at home.
public class UParticleSystem : MonoBehaviour {
	#region public Properties
	public Transform PrefabParticle;
	public Transform CableStart;
	public Transform CableEnd;
	public int CableLength = 10;
	public int NumSegments = 10;
	public int SolverIterations = 1;
	#endregion

	#region private Properties
	private List<FParticle> Particles = new List<FParticle>();
	private LineRenderer _lineRenderer;
	private float TimeRemainder = 0f;
	private float SubstepTime = 0.02f;
	#endregion

	public float mass = 10f;


	public Vector3 dumping = new Vector3(0.5f, 1f, 0.5f);


	public float GravityModifier = 1f;

	#region Unity Methods
	void Start() {
		int NumParticles = NumSegments + 1;
		Particles.Clear();
		
		// Use linerenderer as visual cable representation
		_lineRenderer = transform.GetComponent<LineRenderer>();
		if (_lineRenderer == null) {
			_lineRenderer = gameObject.AddComponent<LineRenderer>();
		}
		_lineRenderer.SetVertexCount(NumSegments);
		_lineRenderer.SetWidth(.2f, .2f);
		_lineRenderer.SetColors(Color.cyan, Color.blue);

		Vector3 Delta = CableEnd.position - CableStart.position;

		for (int ParticleIndex = 0; ParticleIndex < NumParticles; ParticleIndex++) {
			Transform newTransform = Instantiate(PrefabParticle, Vector3.zero, Quaternion.identity) as Transform;
			newTransform.rotation = Quaternion.Euler(new Vector3(0, 0, 90f));
			newTransform.localScale =  Vector3.one * CableLength / (NumSegments  * 2);

			float Alpha = (float)ParticleIndex / (float)NumParticles;
			Vector3 InitializePosition = CableStart.transform.position + (Alpha * Delta);

			FParticle particle = newTransform.GetComponent<FParticle>();
			particle.position = InitializePosition;
			particle.OldPosition = InitializePosition;
			particle.transform.parent = this.transform;
			particle.name = "Particle_0" + ParticleIndex.ToString();
			Particles.Add(particle);

			if (ParticleIndex == 0 || ParticleIndex == (NumParticles - 1)) {
				particle.bFree = false;
			} else {
				particle.bFree = true;
			}
		}
	}

	void Update() {
		// Update start+end positions first
		FParticle StartParticle = Particles[0];
		StartParticle.position = StartParticle.OldPosition = CableStart.position;
		
		FParticle EndParticle = Particles[NumSegments];
		EndParticle.position = EndParticle.OldPosition = CableEnd.position;

		Vector3 Gravity = Physics.gravity;
		float UseSubstep = Mathf.Max(SubstepTime, 0.005f);

		TimeRemainder += Time.deltaTime;
		while (TimeRemainder > UseSubstep) {
			PreformSubstep(UseSubstep, Gravity);
			TimeRemainder -= UseSubstep;
		}

		SetAngles();
	}
	#endregion

	#region private Methods
	private void PreformSubstep(float InSubstepTime, Vector3 Gravity) {
		VerletIntegrate(InSubstepTime, Gravity);
		SolveConstraints();
	}

	private void VerletIntegrate(float InSubstepTime, Vector3 Gravity) {
		int NumParticles = NumSegments + 1;
		float SubstepTimeSqr = InSubstepTime * InSubstepTime;

		for (int ParticleIndex = 0; ParticleIndex < NumParticles; ParticleIndex++) {
			FParticle particle = Particles[ParticleIndex];
			if (particle.bFree) {
				Vector3 v = (particle.position - particle.OldPosition);
				Vector3 Velocity =  new Vector3(v.x * dumping.x, v.y * dumping.y, v.z * dumping.z);
				Vector3 NewPosition = particle.position + Velocity + (SubstepTimeSqr * Gravity );
				NewPosition.y = Mathf.Max(0, NewPosition.y);

				particle.OldPosition = particle.position;
				particle.position = NewPosition;
			}
		}
	}

	private void SolveConstraints() {
		float SegmentLength = CableLength/(float)NumSegments;
		
		// For each iteration
		for (int IterationIndex = 0; IterationIndex < SolverIterations; IterationIndex++) {
			// For each segment
			for (int SegmentIndex = 0; SegmentIndex < NumSegments; SegmentIndex++) {
				FParticle ParticleA = Particles[SegmentIndex];
				FParticle ParticleB = Particles[SegmentIndex + 1];
				// Solve for this pair of particles
				SolveDistanceConstraint(ParticleA, ParticleB, SegmentLength);

				// Update render position
				//_lineRenderer.SetPosition(SegmentIndex, ParticleA.position);
			}
		}
	}

	void SolveDistanceConstraint(FParticle ParticleA, FParticle ParticleB, float DesiredDistance) {
		// Find current difference between particles
		Vector3 Delta = ParticleB.position - ParticleA.position;
		float CurrentDistance = Delta.magnitude;
		float ErrorFactor = (CurrentDistance - DesiredDistance) / CurrentDistance;
		
		// Only move free particles to satisfy constraints
		if (ParticleA.bFree && ParticleB.bFree) {
			ParticleA.position += ErrorFactor * 0.5f * Delta;
			ParticleB.position -= ErrorFactor * 0.5f * Delta;
		} else if (ParticleA.bFree) {
			ParticleA.position += ErrorFactor * Delta;
		} else if (ParticleB.bFree) {
			ParticleB.position -= ErrorFactor * Delta;
		}
	}
	#endregion

	void SetAngles() {
		for (int i = 1; i + 1 < Particles.Count; ++i) {
			var diff = Particles[i + 1].position - Particles[i - 1].position;
			Particles[i].gameObject.transform.rotation = Quaternion.LookRotation(diff) * Quaternion.Euler(new Vector3(90, 0, 90));
			if (i % 2 == 0) {
				Particles[i].gameObject.transform.rotation *= Quaternion.Euler(new Vector3(90, 0, 0));
			}
		}
	}

}