using UnityEngine;

public abstract class EnemyState : EntityState
{
    protected Enemy enemy;
    
    protected EnemyState(Enemy enemy, StateMachine stateMachine, string animBoolName) 
        : base(enemy, stateMachine, animBoolName)
    {
        this.enemy = enemy;
    }
}
