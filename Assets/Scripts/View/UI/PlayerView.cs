using UnityEngine.UIElements;

public class PlayerView
{
    private VisualElement _playerPanel;
    private TextElement _score;
    // Constructor
    public PlayerView(string name, VisualElement rootElement)
    {
        rootElement.Q<Label>().text = name;
        _playerPanel = rootElement.Q("PlayerPanel");
    }
    public void SetHighlighted(bool highlight)
    {
        string className = highlight ? "active" : "inactive";
        //Only modify if necessary
        if (_playerPanel.ClassListContains(className)) return;
        _playerPanel.ClearClassList();
        _playerPanel.AddToClassList(className);
    }
}
