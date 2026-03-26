using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    Idle,
    Wander,
    Follow,
    Attack,
    Die
};

public enum EnemyType
{
    Melee,
    Ranged
};

public class EnemyController : MonoBehaviour
{
    GameObject player;

    public EnemyState currentState = EnemyState.Idle;
    public EnemyType enemyType;

    public float range;
    public float speed;
    public float attackRange;
    public float coolDown;
    //public float bulletspeed;

    private bool chooseDir = false;

    private bool dead = false;

    private bool coldownAttack = false;

    public bool notInRoom = false;

    private bool isActiveRoom = false;

    private Vector3 randomDir;

    public GameObject bulletPrefab;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        // Если комната активна, то переходим в состояние Wander, иначе оставляем Idle
        if (isActiveRoom)
        {
            currentState = EnemyState.Wander;
        }
        else
        {
            currentState = EnemyState.Idle;
        }
    }

    private void Update()
    {
        if(isActiveRoom)
        {
            switch (currentState)
            {
                case (EnemyState.Idle):
                    Idle();
                    break;

                case (EnemyState.Wander):
                    Wander();
                    break;

                case (EnemyState.Follow):
                    Follow();
                    break;

                case (EnemyState.Die):
                    break;

                case (EnemyState.Attack):
                    Attack();
                    break;
            }
        }
        
        if(!notInRoom)
        {
            if (IsPlayerInRange(range) && currentState != EnemyState.Die)
            {
                currentState = EnemyState.Follow;
            }
            else if (!IsPlayerInRange(range) && currentState != EnemyState.Die)
            {
                currentState = EnemyState.Wander;
            }

            if (Vector3.Distance(transform.position, player.transform.position) <= attackRange)
            {
                currentState = EnemyState.Attack;
            }
        }
        else
        {
            currentState = EnemyState.Wander;
        }

    }

    private void Idle()
    {
        throw new System.NotImplementedException();
    }

    private bool IsPlayerInRange(float range)
    {
        return Vector3.Distance(transform.position, player.transform.position) <= range;
    }

    private IEnumerator ChooseDirection()
    {
        chooseDir = true;

        yield return new WaitForSeconds(Random.Range(2f, 8f));

        randomDir = new Vector3(0, 0, Random.Range(0, 360));

        Quaternion nextRotation = Quaternion.Euler(randomDir);

        transform.rotation = Quaternion.Lerp(transform.rotation, nextRotation, Random.Range(0.5f, 2.5f));

        chooseDir = false;
    }
   
    private void Wander()
    {
        if(!chooseDir)
        {
            StartCoroutine(ChooseDirection());
        }

        transform.position += -transform.right * speed * Time.deltaTime;

        if(IsPlayerInRange(range))
        {
            currentState = EnemyState.Follow;
        }
    }

    private void Follow()
    {
       transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    public void Death()
    {
        RoomController.Instance.StartCoroutine(RoomController.Instance.RoomCorountine());
        Destroy(gameObject);
    }

    private void Attack()
    {
        if(!coldownAttack)
        {
           switch(enemyType)
           {
                case (EnemyType.Melee):
                    GameController.DamagePlayer(1);
                    StartCoroutine(CoolDown());
                    break;

                case (EnemyType.Ranged):
                    GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity) as GameObject;
                    bullet.GetComponent<BulletController>().GetPlayer(player.transform);
                    bullet.AddComponent<Rigidbody2D>().gravityScale = 0;
                    bullet.GetComponent<BulletController>().isEnemyBullet = true;
                    StartCoroutine(CoolDown());
                    break;
           }
        }
    }

    private IEnumerator CoolDown()
    {
        coldownAttack = true;
        yield return new WaitForSeconds(coolDown);
        coldownAttack = false;

    }

    public void SetActiveRoom(bool active)
    {
        isActiveRoom = active;
    }
}
