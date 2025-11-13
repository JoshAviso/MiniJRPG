using UnityEngine;
using System;

[CreateAssetMenu(fileName = "New Battle Action", menuName = "Scriptables/Combat/BattleActions/Base Action")]
[Serializable] public class IBattleAction : ScriptableObject
{
    [SerializeField] private string _actionName;
    public string ActionName { get { return _actionName; } }
    [SerializeField, TextArea(1, 1)] private string _useText;
    public string UseText { get { return _useText; } }
    [SerializeField, TextArea(1, 1)] private string _shortDescription;
    public string ShortDescription { get { return _shortDescription; } }
    [SerializeField, TextArea(3, 3)] private string _longDescription;
    public string LongDescription { get { return _longDescription; } }

    public virtual void TriggerAction()
    {
        LogUtils.LogWarning($"{_actionName} Battle Action trigger not defined!");
    }
}
