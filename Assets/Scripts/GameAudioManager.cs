
using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance;

    private AudioSource[] audioSources;
    private AudioSource sfxSource;
    private void Start()
    {
        audioSources = GetComponents<AudioSource>();
        sfxSource = audioSources[1];
    }

    public AudioClip crystalHit;
    public AudioClip megaSlash;
    public AudioClip monsterHit;
    public AudioClip monsterGroan;
    public AudioClip bossGroan;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayCrystalHit()
    {
        sfxSource.PlayOneShot(crystalHit);
    }

    public void PlayMegaSlash()
    {
        sfxSource.PlayOneShot(megaSlash);
    }

    public void PlayMonsterHit()
    {
        sfxSource.PlayOneShot(monsterHit);
    }

    public void PlayMonsterGroan()
    {
        sfxSource.PlayOneShot(monsterGroan);
    }

    public void PlayBossGroan()
    {
        sfxSource.PlayOneShot(bossGroan);
    }
}