using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioMixer musicMixer;
    public AudioMixer soundMixer;

    public AudioSource mAudioSource;

    public AudioClip click;
    public AudioClip atras;
    public AudioClip seleccionar;
    public AudioClip colocar;
    public AudioClip atacar;
    public AudioClip cura;
    public AudioClip defender;
    public AudioClip quemar;
    public AudioClip cutter;
    public AudioClip bombilla;
    public AudioClip E_ataque;
    public AudioClip E_cura;
    public AudioClip quitar_mana;
    public AudioClip quitar_manoD;
    public AudioClip quitar_manoI;
    public AudioClip sinergiaDA;
    public AudioClip sinergiaEA;
    public AudioClip sinergiaDC;
    public AudioClip sinergiaEC;
    public AudioClip latidos;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        mAudioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        LoadVolume();
    }

    private void LoadVolume()
    {
        float musicVolume = PlayerPrefs.HasKey("Music") ? PlayerPrefs.GetFloat("Music") : 1f;
        float soundVolume = PlayerPrefs.HasKey("Sound") ? PlayerPrefs.GetFloat("Sound") : 1f;

        musicMixer.SetFloat("Volume", Mathf.Log10(musicVolume) * 20);
        soundMixer.SetFloat("Volume", Mathf.Log10(soundVolume) * 20);
    }

    public void SetMusic(float volume)
    {
        volume = Mathf.Clamp(volume, 0.001f, 1f);
        musicMixer.SetFloat("Volume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Music", volume);
        PlayerPrefs.Save();
    }

    public void SetSound(float volume)
    {
        volume = Mathf.Clamp(volume, 0.001f, 1f);
        soundMixer.SetFloat("Volume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Sound", volume);
        PlayerPrefs.Save();
    }

    public void PlayClick()
    {
        mAudioSource.PlayOneShot(click);
    }

    public void PlayAtras()
    {
        mAudioSource.PlayOneShot(atras);
    }

    public void PlaySeleccionar()
    {
        mAudioSource.PlayOneShot(seleccionar);
    }

    public void PlayColocar(){
        mAudioSource.PlayOneShot(colocar);
    }

    public void PlayAtacar(){
        mAudioSource.PlayOneShot(atacar);
    }

    public void PlayCura(){
        mAudioSource.PlayOneShot(cura);
    }

    public void PlayDefender(){
        mAudioSource.PlayOneShot(defender);
    }

    public void PlayQuemar(){
        mAudioSource.PlayOneShot(quemar);
    }

    public void PlayCutter(){
        mAudioSource.PlayOneShot(cutter);
    }

    public void PlayBombilla(){
        mAudioSource.PlayOneShot(bombilla);
    }

    public void PlayEataque(){
        mAudioSource.PlayOneShot(E_ataque);
    }
    
    public void PlayEcura(){
        mAudioSource.PlayOneShot(E_cura);
    }

    public void PlayQuitarmana(){
        mAudioSource.PlayOneShot(quitar_mana);
    }

    public void PlayQuitarmanoD(){
        mAudioSource.PlayOneShot(quitar_manoD);
    }

    public void PlayQuitarmanoI(){
        mAudioSource.PlayOneShot(quitar_manoI);
    }

    public void PlaySinergiaDA(){
        mAudioSource.PlayOneShot(sinergiaDA);
    }

    public void PlaySinergiaEA(){
        mAudioSource.PlayOneShot(sinergiaEA);
    }

    public void PlaySinergiaDC(){
        mAudioSource.PlayOneShot(sinergiaDC);
    }

    public void PlaySinergiaEC(){
        mAudioSource.PlayOneShot(sinergiaEC);
    }

    public void PlayLatidos(){
        mAudioSource.clip = latidos;
        mAudioSource.Play();
    }
}
