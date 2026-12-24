using Godot;
// Состояние восстановления здоровья
public partial class Recover : State
{
    [Export] public float HealRate = 25f;
    [Export] public float DetectionRadius = 4f;

    private Enemy Enemy => (Enemy)Machine.Entity;

    public override void Enter()
    {
        Enemy.Stop();
        Enemy.SetColor(Colors.Green);
    }

    public override void Process(double delta)
    {
        Enemy.Health = Mathf.Min(
            Enemy.MaxHealth,
            Enemy.Health + HealRate * (float)delta
        );
// Если к моменту восстановления здоровья игрок находится в зоне досягаемости,
// то перейти в состояние преследования, иначе патрулировать
        if (Enemy.Health >= Enemy.MaxHealth)
        {
            if (Enemy.GlobalPosition.DistanceTo(Enemy.Target.GlobalPosition)
                <= DetectionRadius)
                Machine.ChangeState("Chase");
            else
                Machine.ChangeState("Patrol");
        }
    }

    public override void Exit()
    {
    }
}