using Managers;
using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] private GameObject[] firstAbility;
    [SerializeField] private GameObject[] secondAbility;
    [SerializeField] private GameObject thirdAbility;
    [SerializeField] public float shootDistanceFromPlayer = 20f;
    private Transform target;
    [SerializeField] private float cooldown = 4f;

    private void Start()
    {
        Attacking();
    }

    private void Attacking()
    {

        StartCoroutine(AbilityAttack());

    }
    private IEnumerator AbilityAttack()
    {
        target = GameManager.Instance?.Player?.transform;

        if (Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
        {
            for (int i = 0; i < firstAbility.Length; i++)
            {

                firstAbility[i].SetActive(true);
                firstAbility[i].GetComponent<EnemyRangeBullet>().enabled = true;
                firstAbility[i].transform.GetChild(0).gameObject.SetActive(true);

                yield return new WaitForSeconds(0.2f);
            }
        }
       
        yield return new WaitForSeconds(cooldown);

        if (Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
        {
            for (int i = 0; i < secondAbility.Length; i++)
            {
                secondAbility[i].SetActive(true);
                secondAbility[i].GetComponent<BossRangeAbilityBullet>().enabled = true;
                secondAbility[i].transform.GetChild(0).gameObject.SetActive(true);
            }
        }
        yield return new WaitForSeconds(cooldown);

        if (Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
        {
            thirdAbility.SetActive(true);
            thirdAbility.GetComponent<EnemyRangeBullet>().enabled = true;
            thirdAbility.transform.GetChild(0).gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(cooldown);
        yield return AbilityAttack();
    }
}
