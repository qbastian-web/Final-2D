using UnityEngine;

public class ExplosionVFX : MonoBehaviour
{
    [SerializeField] private float _lifetime = 2f;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _explosionSound;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _explosionSound.Play();
        //Don't want gameobject to be destroyed before audio is finished playing
        Destroy(gameObject, _lifetime);
    }

    public void endAnimation()
    {
        GetComponent<Renderer>().enabled = false;
    }
}