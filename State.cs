using Godot;
// Базовый класс состояний
public abstract partial class State : Node
{
	protected StateMachine Machine => GetParent<StateMachine>(); 
	// Действия при входе в состояние
	public abstract void Enter();
	// Обновление активного состояния
	public abstract void Process(double delta);
	// Действия при выходе из состояния
	public abstract void Exit();
}
