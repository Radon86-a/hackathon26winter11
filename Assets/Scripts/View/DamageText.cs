using UnityEngine;

public class DamageText : MonoBehaviour
{
    private float timer;
    void Awake()
    {
        timer = 1;
    }
    void Update()
    {
        timer -= Time.deltaTime;
        Vector3 dir = new Vector3(0, 50, 0);
        transform.Translate(dir * Time.deltaTime);
        if(timer <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
