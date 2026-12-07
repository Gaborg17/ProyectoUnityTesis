using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NpcHealthHandler : MonoBehaviour, IDamageable
{
    public int health;
    public int maxHealth;

    [SerializeField] private int dropAmount;

    private NpcStateMachine stateMachine;

    public GameObject particlePrefab;
    public GameObject particlePrefabInstance;

    private void Start()
    {
        stateMachine = GetComponent<NpcStateMachine>();
        health = maxHealth;
    }
    public void OnTakeDamage(int damage)
    {
        health -= damage;
        particlePrefabInstance = Instantiate(particlePrefab, transform.position, transform.rotation);
        stateMachine.NpcAnimator.SetTrigger("Pain");
        
        if (!stateMachine.Escaping)
        {
            stateMachine.Escape();
        }
        if (health <= 0)
        {
            stateMachine.NpcAnimator.SetBool("Death", true);
            stateMachine.NpcAnimator.SetBool("Walking", false);
            stateMachine.NpcAnimator.SetBool("Scared", false);
            OnDeath();
        }
    }


    public void OnDeath()
    {
        GetComponent<BoxCollider>().enabled = false;
        StartCoroutine(DeathDelay());
        GetComponent<DropOnDeath>().DropLoot(dropAmount);
        Destroy(particlePrefabInstance, 1f);
        stateMachine.Agent.isStopped = true;
        if (TutorialManager.Instance != null )
        {
            if (TutorialManager.Instance.actualMission == null) return;
            if (TutorialManager.Instance.actualMission.missionType != MissionData.MissionType.DefeatNpc) return;
            TutorialManager.Instance.DefeatMissionValidate();

        }
    }

    public IEnumerator DeathDelay()
    {
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false);
    }
}
