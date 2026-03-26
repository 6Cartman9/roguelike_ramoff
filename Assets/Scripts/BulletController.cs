using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float lifeTime;
    public float enemyBulletRange;

    public bool isEnemyBullet = false;

    private Vector2 lastPos;
    private Vector2 currPos;
    private Vector2 playerPos;


    void Start()
    {
        StartCoroutine(DeathDealay());
        if(!isEnemyBullet)
        {
            transform.localScale = new Vector2(GameController.BuletSize, GameController.BuletSize);
        }
    }

    private void Update()
    {
        if(isEnemyBullet)
        {
            currPos = transform.position;
            transform.position = Vector2.MoveTowards(transform.position, playerPos, enemyBulletRange * Time.deltaTime);
            if(currPos == lastPos)
            {
                Destroy(gameObject);
            }
            lastPos = currPos;
        }
    }

    IEnumerator DeathDealay()
    {
        yield return new WaitForSeconds(lifeTime);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Enemy" && !isEnemyBullet)
        {
            collision.gameObject.GetComponent<EnemyController>().Death();
            Destroy(gameObject);
        }

        if (collision.tag == "Player" && isEnemyBullet)
        {
            GameController.DamagePlayer(1);
            Destroy(gameObject);
        }
    }

    public void GetPlayer(Transform player)
    {
        playerPos = player.position;
    }
}
