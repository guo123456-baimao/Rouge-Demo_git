public class Enemy_State
{
    public Enemy_StateMachine stateMachine;
    public Enemy_Controller enemy;
    public string animBoolName;

    public Enemy_State(Enemy_StateMachine stateMachine, Enemy_Controller enemy, string animBoolName)
    {
        this.stateMachine = stateMachine;
        this.enemy = enemy;
        this.animBoolName = animBoolName;
    }
    public virtual void EnterState()
    {
        enemy.enemyView.anim.SetBool(animBoolName, true);
    }
    public virtual void ExitState()
    {
        enemy.enemyView.anim.SetBool(animBoolName, false);
    }
    public virtual void UpdateState()
    {
    }
}
