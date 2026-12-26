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
    public AudioClip heal_SE;
    public AudioClip[] enemy_attack_se;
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

    public void AttackSE()
    {
        AudioClip targetClip = attackSE != null ? attackSE : SE;
        PlaySE(targetClip);
    }
    public void HealSE()
    {
        AudioClip targetClip = heal_SE != null ? heal_SE : SE;
        PlaySE(targetClip);
    }
    public void AttackFromEnemySE(int enemy_num)
    {
        AudioClip targetClip = enemy_attack_se[enemy_num] != null ? enemy_attack_se[enemy_num] : SE;
        PlaySE(targetClip);
    }

}
