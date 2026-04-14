using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManagers : MonoBehaviour
{
    AudioSource source;
    [SerializeField] float maxDistanceSound;
    [SerializeField] Transform character;
    [SerializeField] [Range(0, 1)] public float globalVolume;
    static SoundManagers instance;
    [Space]


    [SerializeField] AudioClip _outBall;
    public static AudioClip outBall;
    [SerializeField] AudioClip _toBall;
    public static AudioClip toBall;
    
    [SerializeField] AudioClip _metalHit1;
    public static AudioClip metalHit1;
    [SerializeField] AudioClip _metalHit2;
    public static AudioClip metalHit2;

    [SerializeField] AudioClip _textAppear;
    public static AudioClip textAppear;

    [SerializeField] AudioClip _electricBuzz;
    public static AudioClip electricBuzz;

    [SerializeField] AudioClip _leverClick;
    public static AudioClip leverClick;
    [SerializeField] AudioClip _buttonPress;
    public static AudioClip buttonPress;
    [SerializeField] AudioClip _buttonClick;
    public static AudioClip buttonClick;
    [SerializeField] AudioClip _simpleClicl;
    public static AudioClip simpleClick;

    [SerializeField] AudioClip _treadmill;
    public static AudioClip treadmill;

    [SerializeField] AudioClip _rumble;
    public static AudioClip rumble;

    [SerializeField] AudioClip _robotStep1;
    public static AudioClip robotStep1;
    [SerializeField] AudioClip _robotStep2;
    public static AudioClip robotStep2;

    [SerializeField] AudioClip _doorOpen;
    public static AudioClip doorOpen;

    [SerializeField] AudioClip _simpleActivation;
    public static AudioClip simpleActivation;

    [SerializeField] AudioClip _spitter;
    public static AudioClip spitter;

    [SerializeField] AudioClip _liftOn;
    public static AudioClip liftOn;
    [SerializeField] AudioClip _liftOff;
    public static AudioClip liftOff;

    [SerializeField] AudioClip _platformBreak;
    public static AudioClip platformBreak;

    private void Awake()
    {
        instance = this;
        if (source == null) source = GetComponent<AudioSource>();
    }

    // Start is called before the first frame update
    void Start()
    {
        outBall = _outBall;
        toBall = _toBall;

        metalHit1 = _metalHit1;
        metalHit2 = _metalHit2;

        textAppear = _textAppear;

        electricBuzz = _electricBuzz;

        leverClick = _leverClick;
        buttonClick = _buttonClick;
        buttonPress = _buttonPress;
        simpleClick = _simpleClicl;

        treadmill = _treadmill;

        rumble = _rumble;

        robotStep1 = _robotStep1;
        robotStep2 = _robotStep2;

        doorOpen = _doorOpen;

        simpleActivation = _simpleActivation;

        spitter = _spitter;

        liftOn = _liftOn;
        liftOff = _liftOff;

        platformBreak = _platformBreak;
    }

    public static void PlaySound(AudioClip sound, Vector2 position)
    {
        instance.source.PlayOneShot(sound, instance.GetSoundRatio(position) * instance.globalVolume);
    }

    protected float GetSoundRatio(Vector2 position)
    {
        
        float dist = ((Vector2)character.position - position).magnitude;
        float ratio = dist / maxDistanceSound;
        if (ratio > 1) return 0;
        else return Mathf.Clamp(1-ratio, 0, 1);

        Debug.Log(dist / maxDistanceSound);
        if (dist > maxDistanceSound) return 0;
        else return (dist / maxDistanceSound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
