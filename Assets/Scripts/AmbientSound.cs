using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbientSound : MonoBehaviour {

    [FMODUnity.EventRef]
    public string music = "event:Soundtrack/guitar";
    private FMOD.Studio.ParameterInstance Filter;
    private FMOD.Studio.EventInstance Soundtrack;


    [Range(0.0f, 1.0f)]
    public float bInt;

    public string birdSound = "event:/SFX/atmo/Birds";
    private FMOD.Studio.ParameterInstance birdsInt;
    private FMOD.Studio.EventInstance Birds;

    [Range(0.0f, 1.0f)]
    public float rInt;

    public string rainSound = "event:/SFX/atmo/Rain";
    private FMOD.Studio.ParameterInstance rainInt;
    private FMOD.Studio.EventInstance Rain;


    // Use this for initialization
    void Start ()
    {
        Birds = FMODUnity.RuntimeManager.CreateInstance(birdSound);
        Birds.getParameter("birdsInt", out birdsInt);
        Birds.start();

        Rain = FMODUnity.RuntimeManager.CreateInstance(rainSound);
        Rain.getParameter("rainInt", out rainInt);
        Rain.start();

        Soundtrack = FMODUnity.RuntimeManager.CreateInstance(music);
        Soundtrack.getParameter("Filter", out Filter);
        Soundtrack.start();
	}


	public void Stop() {
		Soundtrack.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		Rain.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		Birds.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
	}
	// Update is called once per frame
	void Update ()
    {
        birdsInt.setValue(bInt);
        rainInt.setValue(rInt);
        //Filter.setValue(rInt);
    }
}
