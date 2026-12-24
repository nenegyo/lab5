using Godot;
// Состояние патрулирования: перемещается между двумя точками,
// пока игрок не окажется в зоне обнаружения
public partial class Patrol : State
{
    [Export] public float Speed = 2f;
    [Export] public float PatrolRadius = 3f;
    [Export] public float DetectionRadius = 4f;
    [Export] public float ArrivalDistance = 0.15f;

    private Vector3 _pointA;
    private Vector3 _pointB;
    private Vector3 _destination;

    private Enemy Enemy => (Enemy)Machine.Entity;
    
    public override void _Ready()
    {
        _pointA = Enemy.GlobalPosition + Vector3.Forward * PatrolRadius;
        _pointB = Enemy.GlobalPosition + Vector3.Back * PatrolRadius;
    }

    public override void Enter()
    {
        _destination = _pointA;
        Enemy.SetColor(Colors.Yellow);
    }

    public override void Process(double delta)
    {
        if (Enemy.GlobalPosition.DistanceTo(Enemy.Target.GlobalPosition) 
            <= DetectionRadius)
        {
            Machine.ChangeState("Chase");
            return;
        }

        if (Enemy.GlobalPosition.DistanceTo(_destination) 
            <= ArrivalDistance)
        {
            _destination = _destination == _pointA ? _pointB : _pointA;
        }

        Enemy.Move(_destination - Enemy.GlobalPosition, Speed);
    }

    public override void Exit()
    {
        Enemy.Stop();
    }
}