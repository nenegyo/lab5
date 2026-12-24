using Godot;
// Состояние погони, преследует и следит за расстоянием до игрока:
// находится ли он в зоне видимости/досягаемости, также следит за здоровьем
public partial class Chase : State
{
    [Export] public float Speed = 3.5f;
    [Export] public float AttackDistance = 1.5f;
    [Export] public float LoseDistance = 6f;
    [Export] public float RetreatHealth = 30f;

    private Enemy Enemy => (Enemy)Machine.Entity;

    public override void Enter()
    {
        Enemy.SetColor(Colors.Orange);
    }

    public override void Process(double delta)
    {
        Vector3 direction = Enemy.Target.GlobalPosition 
                            - Enemy.GlobalPosition;

        float distance = direction.Length();
// Сперва проверка здоровья: приоритетнее его восстановить, прежде чем атаковать
        if (Enemy.Health <= RetreatHealth)
            Machine.ChangeState("Retreat");
        else if (distance <= AttackDistance)
            Machine.ChangeState("Attack");
        else if (distance > LoseDistance)
            Machine.ChangeState("Patrol");
        else
            Enemy.Move(direction, Speed);
    }

    public override void Exit()
    {
        Enemy.Stop();
    }
}