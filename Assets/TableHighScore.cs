using System.Text;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TableHighScore : MonoBehaviour
{
    [SerializeField] private TMP_Text tableText;

    void Awake()
    {
        if (!tableText) tableText = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        HighScore.OnChanged += Refresh;  // s’abonne
        Refresh();                       // remplit tout de suite
    }

    void OnDisable()
    {
        HighScore.OnChanged -= Refresh;  // se désabonne
    }

    public void Refresh()
    {
        if (!tableText) return;

        var scores = HighScore.Scores; // IReadOnlyList<int> triée desc
        var sb = new StringBuilder();

        for (int i = 0; i < HighScore.Capacity; i++)
        {
            int val = (i < scores.Count) ? scores[i] : 0;
            sb.AppendLine($"{i + 1}. {(val > 0 ? val.ToString() : "-")}");
        }

        tableText.text = sb.ToString();
    }
}
