public class Skeleton_State : Enemy_State
{
    protected Skeleton_Controller skeleton;
    protected Skeleton_StateMachine skeletonStateMachine;

    public Skeleton_State(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
        this.skeletonStateMachine = stateMachine;
        this.skeleton = skeleton;
    }
}