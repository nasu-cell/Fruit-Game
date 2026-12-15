using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private PlayerInput playerInput;

    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioClip bgmClip;

    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private AudioClip mergeClip;
    [SerializeField]
    private AudioClip dropClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        playerInput.OnDrop += PlayDropSE;
    }
    private void OnDisable()
    {
        playerInput.OnDrop -= PlayDropSE;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayBGM()
    {
        bgmSource.clip = bgmClip; 
        bgmSource.loop = true;    
        bgmSource.Play();
    }
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlayMergeSE()
    {
        seSource.PlayOneShot(mergeClip);
    }
    public void PlayDropSE()
    {
        seSource.PlayOneShot(dropClip);
    }
}
