using System.Collections;
using Unity.GraphToolkit.Editor;
using UnityEngine;

public class skeletpill : MonoBehaviour
{
    Vector2 direktion;
    Rigidbody2D rb;
    GameObject finde;
    [SerializeField] private int speed = 7;
    [SerializeField] private float damage = 5f;
    [SerializeField] public Animator animator;
    private bool destrying = false;
    [SerializeField] private  LayerMask enemyLayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        direktion = transform.right;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(destrying == false)
        {
            rb.linearVelocity = direktion * speed;
        } else
        {
            rb.linearVelocity = direktion * 0;
        }
       

    }

    private IEnumerator OnCollisionEnter2D(Collision2D collision)
    {
        finde = collision.gameObject;
        destrying = true;

        if (finde.layer != enemyLayer)
        {
            if (finde.tag == "Player")
            {
                finde.GetComponent<movment>().health -= damage;
            }
            //animator.Play("slut", 0, 0f);
            //yield return null;
            //while (!animator.GetCurrentAnimatorStateInfo(0).IsName("slut"))
            // {

            //yield return null;
            // }
            // while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            //  {

            //    yield return null;
            //}
            yield return new WaitForSeconds(5f);

            Destroy(gameObject);
            
        }

    }
}
