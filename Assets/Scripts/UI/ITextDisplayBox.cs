using UnityEngine;
using System.Collections.Generic;

public abstract class ITextDisplayBox : MonoBehaviour
{
    // For overriding
    public abstract void SetText(string text); 
    public abstract void RevertText(uint count);
    public abstract void ClearText();

    [Header("Config")]
    [SerializeField] private uint _historyLength = 3;
    private List<string> _textHistory = new();

    public void SetHistoryLength(uint length){
        _historyLength = length;

        if(_textHistory.Count > _historyLength){
            _textHistory.RemoveRange(0, _textHistory.Count - (int)_historyLength);
        }
    }

    protected void AddToHistory(string text){
        _textHistory.Add(text);

        if(_textHistory.Count > _historyLength){
            _textHistory.RemoveRange(0, 1);
        }
    }

    protected string PopHistory(uint count = 1){
        if(count == 0) return "";
        //if(count > _historyLength) LogUtils.LogWarning(this, $"Trying to pop more than history length: {count} > {_historyLength}");
        if(count >= _textHistory.Count){
            string output1 = _textHistory[0];
            _textHistory.Clear();
            return output1;
        }

        int targetIndex = _textHistory.Count - (int)count;
        string output2 = _textHistory[targetIndex];
        _textHistory.RemoveRange(targetIndex, (int)count);
        return output2;
    }
}
