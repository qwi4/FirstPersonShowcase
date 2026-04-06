using System.Collections.Generic;

namespace SingleHistory.Application.AI
{
    using Domain.AI;

    public sealed class AiStateMachine
    {
        private readonly Dictionary<AiStateId, IAiState> _states = new();
        private IAiState _currentState;

        public AiStateId CurrentStateId => _currentState?.Id ?? AiStateId.Idle;
        public bool IsCurrentStateComplete => _currentState?.IsComplete ?? true;

        public void RegisterState(IAiState state)
        {
            _states[state.Id] = state;
        }

        public void SetState(AiStateId id)
        {
            if (_currentState != null && _currentState.Id == id)
                return;

            if (!_states.TryGetValue(id, out var next))
                return;

            _currentState?.Exit();
            _currentState = next;
            _currentState.Enter();
        }

        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);
        }

        public void Shutdown()
        {
            _currentState?.Exit();
            _currentState = null;
        }
    }
}