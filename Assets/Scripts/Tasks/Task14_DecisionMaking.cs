using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Task14_DecisionMaking : MovingEntity
{
	SteeringBehaviour_Manager m_SteeringBehaviours;
    DecisionMaking m_DecisionMaking;
    
    float m_ScanRange = 5f;
    public int m_Team;

    protected Vector2 m_HealthPickupLocation;
    protected Vector2 m_AmmoPickupLocation;

    protected override void Awake()
    {
        base.Awake();

        m_SteeringBehaviours = GetComponent<SteeringBehaviour_Manager>();

        if (!m_SteeringBehaviours)
            Debug.LogError("Object doesn't have a Steering Behaviour Manager attached", this);

        m_DecisionMaking = GetComponent<DecisionMaking>();

        if(!m_DecisionMaking)
        {
            Debug.LogError("Object doesn't have a decison making system attached", this);
        }

        PickupManager.OnPickUpSpawned += PickupSpawned;

        Health health = GetComponent<Health>();

        if(!health)
            Debug.LogError("Object doesn't have a health system attached", this);

        health.OnHealthDepleted += OnDeath;

        

    }

    protected override Vector2 GenerateVelocity()
    {
        return m_SteeringBehaviours.GenerateSteeringForce();
    }

    // Update is called once per frame
    public void Update()
    {
        Scan();
        if (m_DecisionMaking)
            m_DecisionMaking.update();
    }

    protected void Scan()
    {
        List<Task14_DecisionMaking> enemies = new List<Task14_DecisionMaking>();

        Collider2D[] entities = Physics2D.OverlapCircleAll(transform.position, m_ScanRange);

        if (entities.Length > 0)
        {
            for (int i = 0; i < entities.Length; i++)
            {
                Task14_DecisionMaking entity = entities[i].GetComponent<Task14_DecisionMaking>();
                if (entity != null && entity.m_Team != m_Team)
                {
                    enemies.Add(entity);
                }
            }
        }

        if (m_DecisionMaking)
            m_DecisionMaking.UpdateEnemyList(enemies);
    }

    void PickupSpawned(Vector2 health, Vector2 ammo)
    {
        m_HealthPickupLocation = health;
        m_AmmoPickupLocation = ammo;
    }

    void OnDeath()
    {
        if(m_Team != 0)
            PlayerUI.OnScoreUpdate.Invoke();
    }
}