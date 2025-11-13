using UnityEngine;
using System.Collections.Generic;
using TMPro;
[ExecuteInEditMode]
public class UseBattleAction : MonoBehaviour
{
    static public int ACTION_HISTORY_MAX = 0;
    [Header("Setup")]
    [SerializeField] private TMP_Text _actionNameBox;

    [Header("Debug")]
    [SerializeField] private bool _debugSetAction = false;
    [SerializeReference] private IBattleAction _debugActionToSet;
    [SerializeReference, ReadOnly] private IBattleAction _currentAction;
    [SerializeReference, ReadOnly] private List<IBattleAction> _previousActions = new();

    public void SetAction(IBattleAction action)
    {
        _previousActions.Add(action);
        _currentAction = action;

        if (_actionNameBox != null) _actionNameBox.text = _currentAction.ActionName;

        if (_previousActions.Count > ACTION_HISTORY_MAX)
            _previousActions.RemoveAt(0);
    }
    public void SetToPreviousAction()
    {
        _currentAction = _previousActions[_previousActions.Count - 1];
        _previousActions.RemoveAt(_previousActions.Count - 1);

        if (_actionNameBox != null) _actionNameBox.text = _currentAction.ActionName;
    }
    public virtual void TriggerAction()
    {
        _currentAction.TriggerAction();
    }

    void Update()
    {
        DebugUpdate();
    }

    #region Debug
    private void DebugUpdate()
    {
        if (_debugSetAction) DebugSetAction();
    }
    private void DebugSetAction()
    {
        _debugSetAction = false;
        SetAction(_debugActionToSet);
    }    
    #endregion Debug
}
