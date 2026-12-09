using UnityEngine;
// Les sons de l'interface et de la construction.
// C'est un "service" : n'importe quel script peut en avoir besoin, dans n'importe quelle scène.
// On en fait donc un singleton : un seul exemplaire, accessible partout avec AudioManager.GetInstance().
public class AudioManager : MonoBehaviour
{
    // "static" : la variable appartient à la classe, pas à un objet. Il n'y en a qu'une pour tout le jeu.
    private static AudioManager _instance;
    [Header("Références")]
    [SerializeField] private AudioSource _audioSource;
    [Header("Sons")]
    [SerializeField] private AudioClip _clickClip;
    [SerializeField] private AudioClip _buildClip;
    [SerializeField] private AudioClip _demolishClip;
    [SerializeField] private AudioClip _errorClip;
    public static AudioManager GetInstance()
    {
        return _instance;
    }
    private void Awake()
    {
        // Un AudioManager existe déjà (venu du menu principal) : celui-ci est en trop
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        // On garde cet objet quand on change de scène
        DontDestroyOnLoad(gameObject);
    }
    public void PlayClick()
    {
        PlayClip(_clickClip);
    }
    public void PlayBuild()
    {
        PlayClip(_buildClip);
    }
    public void PlayDemolish()
    {
        PlayClip(_demolishClip);
    }
    public void PlayError()
    {
        PlayClip(_errorClip);
    }
    private void PlayClip(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }
        // PlayOneShot : plusieurs sons peuvent se superposer sans se couper
        _audioSource.PlayOneShot(clip);
    }
}
