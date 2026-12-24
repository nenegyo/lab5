using Godot;
// Состояние отступления, чтобы враг ушел на безопасное расстояние после атаки
public partial class Retreat : State
{
    [Export] public float Speed = 4f;
    [Export] public float SafeDistance = 5f;
    [Export] public float MaxRetreatTime = 2f;

    private float _timer;

    private Enemy Enemy => (Enemy)Machine.Entity;

    public override void Enter()
    {
        _timer = 0f;
        Enemy.SetColor(Colors.Blue);
    }

    public override void Process(double delta)
    {
        _timer += (float)delta;

        Vector3 direction = Enemy.GlobalPosition
                            - Enemy.Target.GlobalPosition;
// Таймер не дает состоянию отступления длиться бесконечно 
        if (direction.Length() >= SafeDistance 
            || _timer >= MaxRetreatTime)
        {
            Machine.ChangeState("Recover");
            return;
        }

        Enemy.Move(direction, Speed);
    }

    public override void Exit()
    {
        Enemy.Stop();
    }
}
