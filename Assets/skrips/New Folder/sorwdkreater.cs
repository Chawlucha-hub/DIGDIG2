using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

public class sorwdkreater : MonoBehaviour
{
    public static bool krietsord = false;
    public GameObject swordPrefab;
    // dager snab
    // slong sord längre 
    //gretsord slow myket skada
    // shott sård alla stats medium'
    void Start()
    { 
        if (krietsord == true)
        {
            sordcreter();
        }
        
    }

    public void sordcreter()
    {
        int rndomsordTyp = Random.Range(1, 256);
        string sordName = "";
        int damatch = 0;
        int ranch = 0;
        int speed = 0;


        if (rndomsordTyp < 100) // medium sord
        {
            sordName = "medium sord";
           damatch = Random.Range(1, 30);
            ranch = 1;
            speed = Random.Range(1, 30);
           

        } else if (rndomsordTyp > 200) // dager
        {
            sordName = "dager";
            damatch = Random.Range(1, 10);
            ranch = -1;
            speed = Random.Range(1, 60);
        }
        else if ((rndomsordTyp >= 100) && (rndomsordTyp < 150)) // long sord
        {
            sordName = "longsord";
            damatch = Random.Range(1, 40);
            ranch = 3;
            speed = Random.Range(1, 15);
        }
        else if ((rndomsordTyp >= 150) && (rndomsordTyp <= 200)) // gret sord
        {
            sordName = "greatsord";
            damatch = Random.Range(1, 60);
            ranch = 2;
            speed = Random.Range(1, 5);
        }

        // 1. Skapa objektet i scenen (om du inte har en prefab ännu kan du byta raden mot: GameObject nyttSvard = GameObject.CreatePrimitive(PrimitiveType.Cube);)
        GameObject nyttSvard = Instantiate(swordPrefab, transform.position + new Vector3(0f,-1f,0f), Quaternion.identity);
        nyttSvard.name = sordName;

        // 2. Hämta (eller lägg till) SwordStats-komponenten på det nya objektet
        sordStats stats = nyttSvard.GetComponent<sordStats>();
        if (stats == null)
        {
            stats = nyttSvard.AddComponent<sordStats>();
        }

        // 3. Skicka över dina framslumpade stats till objektet
        stats.swordName = sordName;
        stats.damage = damatch;
        stats.range = ranch;
        stats.speed = speed;
    }

    
}
