using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

[RequireComponent(typeof(AudioSource))]
public class SEManager : MonoBehaviour
{
    public static SEManager Instance{get;private set;}
    private AudioSource audioSource = null;
    public AudioClip SE;
    public AudioClip attackSE;
    // public AudioClip Name;でSEを追加できる
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySE(AudioClip clip)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.Log("audioSource = null");
        }
    } 

    public void Attack()
    {
        AudioClip targetClip = attackSE != null ? attackSE : SE;
        PlaySE(targetClip);
    }

}
