using System.Collections;
using UnityEngine;

public class SpawerPipe : MonoBehaviour
{
    [SerializeField]
    private GameObject pipeHolder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnPipe());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnPipe()
    {
        if (BlueBird.isAlive)
        {
            yield return new WaitForSeconds(2f);
            Vector3 temp = pipeHolder.transform.position;
            temp.y = Random.Range(-0.8f, 2.8f);
            Instantiate(pipeHolder, temp, Quaternion.identity);
            StartCoroutine(SpawnPipe());
        }
    }
}
