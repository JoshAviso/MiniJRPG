using UnityEngine;
using TMPro;

public class TMP_TextDisplayBox : ITextDisplayBox
{
    [SerializeReference] private TMP_Text _textBox;

    public override void SetText(string text) {
        _textBox.text = text;
        AddToHistory(text);
    }
    public override void RevertText(uint count){
        string text = PopHistory(count);
        _textBox.text = text;
    }
    public override void ClearText(){
        _textBox.text = string.Empty;
    }

    void Start(){
        if(_textBox == null) _textBox = GetComponentInChildren<TMP_Text>();
    }
}