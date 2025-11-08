
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class enemyAI : MonoBehaviour
{
    public NavMeshAgent ai;
    public List<Transform> destinations;
    public Animator aiAnim;
    public float walkSpeed, chaseSpeed, minIdleTime, maxIdleTime, idleTime, sightDistance, catchDistance, chaseTime, minChaseTime, maxChaseTime, jumpscareTime;
    public bool walking, chasing;
    public Transform player;
    Transform currentDest;
    Vector3 dest;
    public Vector3 rayCastOffset;
    public string deathScene;
    public float aiDistance;
    public GameObject hideText, stopHideText;

    [Header("SoundFX")]
    [SerializeField] AudioClip[] footSteps;
    [SerializeField] AudioClip jumpScare;
    private AudioSource _audioSource;

    [Header("Proximity Sound")]
    [SerializeField] AudioClip proximityLoop;    
    [SerializeField] float proximityDistance = 4f;
    private bool isPlayingProximity = false;
    private AudioSource _proximitySource;

    void Start()
    {
        walking = true;
        currentDest = destinations[Random.Range(0, destinations.Count)];
        _audioSource = GetComponent<AudioSource>();
      

        _proximitySource = gameObject.AddComponent<AudioSource>();
        _proximitySource.playOnAwake = false;
        _proximitySource.loop = true;
    }
    void Update()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        RaycastHit hit;
        aiDistance = Vector3.Distance(player.position, this.transform.position);
        if (Physics.Raycast(transform.position + rayCastOffset, direction, out hit, sightDistance))
        {
            if (hit.collider.gameObject.tag == "Player")
            {
                walking = false;
                StopCoroutine("stayIdle");
                StopCoroutine("chaseRoutine");
                StartCoroutine("chaseRoutine");
                chasing = true;
            }
        }
        if (chasing == true)
        {
            dest = player.position;
            ai.destination = dest;
            ai.speed = chaseSpeed;
            aiAnim.ResetTrigger("walk");
            aiAnim.ResetTrigger("idle");
            aiAnim.SetTrigger("sprint");
            if (aiDistance <= catchDistance)
            {
                player.gameObject.SetActive(false);
                aiAnim.ResetTrigger("walk");
                aiAnim.ResetTrigger("idle");
                hideText.SetActive(false);
                stopHideText.SetActive(false);
                aiAnim.ResetTrigger("sprint");
                aiAnim.SetTrigger("jumpscare");
                StopAllSounds(true);
                PlayOneShotVar(jumpScare, 0.4f, new Vector2(0.95f, 1.0f));
                StartCoroutine(deathRoutine());
                chasing = false;
            }
        }
        if (walking == true)
        {
            dest = currentDest.position;
            ai.destination = dest;
            ai.speed = walkSpeed;
            aiAnim.ResetTrigger("sprint");
            aiAnim.ResetTrigger("idle");
            aiAnim.SetTrigger("walk");
            if (ai.remainingDistance <= ai.stoppingDistance)
            {
                aiAnim.ResetTrigger("sprint");
                aiAnim.ResetTrigger("walk");
                aiAnim.SetTrigger("idle");
                ai.speed = 0;
                StopCoroutine("stayIdle");
                StartCoroutine("stayIdle");
                walking = false;
            }
        }

       
        float playerDist = Vector3.Distance(player.position, transform.position);

        if (playerDist <= proximityDistance && !isPlayingProximity)
        {
            _proximitySource.clip = proximityLoop;
            _proximitySource.volume = 0f;
            _proximitySource.Play();
            _proximitySource.DOFade(0.5f, 1f); // fade in
            isPlayingProximity = true;
        }
        else if (playerDist > proximityDistance && isPlayingProximity)
        {
            _proximitySource.DOFade(0f, 1f).OnComplete(() => _proximitySource.Stop()); // fade out
            isPlayingProximity = false;
        }





    }
    public void stopChase()
    {
        walking = true;
        chasing = false;
        StopCoroutine("chaseRoutine");
        currentDest = destinations[Random.Range(0, destinations.Count)];
    }
    IEnumerator stayIdle()
    {
        idleTime = Random.Range(minIdleTime, maxIdleTime);
        yield return new WaitForSeconds(idleTime);
        walking = true;
        currentDest = destinations[Random.Range(0, destinations.Count)];
    }
    IEnumerator chaseRoutine()
    {
        chaseTime = Random.Range(minChaseTime, maxChaseTime);
        yield return new WaitForSeconds(chaseTime);
        stopChase();
    }
    IEnumerator deathRoutine()
    {
        yield return new WaitForSeconds(jumpscareTime);
        SceneManager.LoadScene(deathScene);
    }

    void PlayOneShotVar(AudioClip clip, float volume = 1f, Vector2? pitchRange = null)
    {
      
        _audioSource.PlayOneShot(clip, volume);
        _audioSource.pitch = 1;
    }

    void StopAllSounds(bool fadeOut = false)
    {
        AudioSource[] allSources = FindObjectsOfType<AudioSource>();

        foreach (AudioSource src in allSources)
        {
          
            if (src == _audioSource)
                continue;

            if (fadeOut)
                src.DOFade(0f, 0.3f).OnComplete(() => src.Stop());
            else
                src.Stop();
        }
    }

}