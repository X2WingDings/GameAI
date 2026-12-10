using System.Collections.Generic;
using UnityEngine;

public abstract class DecisionMaking : MonoBehaviour
{
    protected List<Task14_DecisionMaking> m_Enemies { get; private set; }

    protected virtual void Awake()
    {
        m_Enemies = new List<Task14_DecisionMaking>();
    }    

    public abstract void update();

    /// <summary>
    /// Updated from the decision making entity to produce a list of enemies in range.
    /// </summary>
    public void UpdateEnemyList(List<Task14_DecisionMaking> enemies)
    {
        m_Enemies.Clear();
        m_Enemies.AddRange(enemies);
    }
}