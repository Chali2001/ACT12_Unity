using System;
using System.Collections.Generic;

public class FSM<T> where T : Enum
{
    class State
    {
        public Action OnEnter;
        public Action OnStay;
        public Action OnExit;
    }

    readonly Dictionary<T, State> _states = new Dictionary<T, State>();
    T _currentState;

    public FSM(T initialState)
    {
        _currentState = initialState;
    }

    State GetState(T state)
    {
        if (!_states.TryGetValue(state, out State s))
        {
            s = new State();
            _states[state] = s;
        }

        return s;
    }

    public void SetOnEnter(T state, Action onEnter)
    {
        GetState(state).OnEnter = onEnter;
    }

    public void SetOnStay(T state, Action onStay)
    {
        GetState(state).OnStay = onStay;
    }

    public void SetOnExit(T state, Action onExit)
    {
        GetState(state).OnExit = onExit;
    }

    public void ChangeState(T newState)
    {
        if (_currentState.Equals(newState))
        {
            return;
        }

        GetState(_currentState).OnExit?.Invoke();
        _currentState = newState;
        GetState(_currentState).OnEnter?.Invoke();
    }

    public void Update()
    {
        GetState(_currentState).OnStay?.Invoke();
    }
}
