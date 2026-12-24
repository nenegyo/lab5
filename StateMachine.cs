using Godot;
// Управление текущим состоянием
public partial class StateMachine : Node
{
    [Export] public string InitialState = "Patrol";

    private State _currentState;

    public CharacterBody3D Entity => GetParent<CharacterBody3D>();

    public override void _Ready()
    {
        ChangeState(InitialState);
    }
// Обновление только активного состояния
    public override void _PhysicsProcess(double delta)
    {
        _currentState?.Process(delta);
    }

    // Переход в новое состояние
    public void ChangeState(string stateName)
    {
        State nextState = GetNode<State>(stateName);

        if (_currentState == nextState)
            return;

        _currentState?.Exit();
        _currentState = nextState;
        _currentState.Enter();
        GD.Print(stateName);
    }
}