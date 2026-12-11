using UnityEngine;

[RequireComponent(typeof(Weapon))]
[RequireComponent(typeof(AudioSource))]
public class WeaponEffects : MonoBehaviour
{
    [SerializeField] private ParticleSystem _muzzleEffect;
    [SerializeField] private AudioClip _shotSound;

    private Weapon _weapon;
    private AudioSource _audioSource;

    private void Awake()
    {
        _weapon = GetComponent<Weapon>();
        _audioSource = GetComponent<AudioSource>();

        _muzzleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void OnEnable()
    {
        _weapon.Shot += OnShot;
    }

    private void OnDisable()
    {
        _weapon.Shot -= OnShot;
        _muzzleEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void OnShot(Vector3 endPoint)
    {
        _audioSource.PlayOneShot(_shotSound);

        _muzzleEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        _muzzleEffect.Play(true);

        _muzzleEffect.Simulate(Time.deltaTime, withChildren: false, restart: false, fixedTimeStep: false);
        _muzzleEffect.Play(false);
    }
}