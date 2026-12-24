using Godot;
// Состояние атаки, контролирующее наносимый и получаемый урон.
// Переходит в состояние отступления, если здоровье слишком низкое.
public partial class Attack : State
{
    [Export] public float AttackDistance = 1.8f;
    [Export] public float AttackInterval = 1f;
    [Export] public float Damage = 10f;
    [Export] public float CounterDamage = 25f;
    [Export] public float RetreatHealth = 30f;
// Таймер, чтобы контролировать скорость нанесения атак
    private float _timer;

    private Enemy Enemy => (Enemy)Machine.Entity;

    public override void Enter()
    {
        Enemy.Stop();
        _timer = 0f;
        Enemy.SetColor(Colors.Red);
    }

    public override void Process(double delta)
    {
        if (Enemy.Health <= RetreatHealth)
        {
            Machine.ChangeState("Retreat");
            return;
        }

        if (Enemy.GlobalPosition.DistanceTo(Enemy.Target.GlobalPosition)
            > AttackDistance)
        {
            Machine.ChangeState("Chase");
            return;
        }

        _timer -= (float)delta;

        if (_timer <= 0f)
        {
            Player player = (Player)Enemy.Target;

            player.Health = Mathf.Max(0f, player.Health - Damage);
            Enemy.Health = Mathf.Max(0f, Enemy.Health - CounterDamage);

            _timer = AttackInterval;
        }
    }

    public override void Exit()
    {
    }
}