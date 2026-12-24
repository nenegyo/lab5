using Godot;
// Враг 
public partial class Enemy : CharacterBody3D
{
    [Export] public Node3D Target { get; set; }
    [Export] public float MaxHealth = 100f;

    public float Health { get; set; }

    public override void _Ready()
    {
        Health = MaxHealth;
    }
// Перемещение врага 
    public void Move(Vector3 direction, float speed)
    {
        direction.Y = 0;
        Velocity = direction.Normalized() * speed;
        MoveAndSlide();
    }

    public void Stop()
    {
        Velocity = Vector3.Zero;
    }
    // Переключение цвета в зависимости от состояния
    public void SetColor(Color color)
    {
        var mesh = GetNode<MeshInstance3D>("MeshInstance3D");

        if (mesh.MaterialOverride is StandardMaterial3D material)
            material.AlbedoColor = color;
    }
}