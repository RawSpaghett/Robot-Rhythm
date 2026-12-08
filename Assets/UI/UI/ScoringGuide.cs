using UnityEngine;
using UnityEngine.UI;
using RobotRhythm.UI;

public class ScoringGuide : MonoBehaviour
{
    [SerializeField] private ScoreDisplay scoring;
    [SerializeField] private Text exampleScore;
    [SerializeField] private Text exampleAccuracy;
    [SerializeField] private Text exampleHits;
    [SerializeField] private RatingStar[] stars;
    [SerializeField] private UiTheme theme;
    private float points;
    private int hits;
    private float totalAccuracy;
    private float multiplier;

    private void OnEnable() => ResetExample();

    // This is a scoring example only. It never sends events to the game.
    public void AddHit(float accuracy)
    {
        accuracy = Mathf.Clamp01(accuracy);
        multiplier = ComboTracker.NextMultiplier(multiplier, accuracy > 0f);
        points += ScoreManager.PointsForHit(accuracy, multiplier);
        totalAccuracy += accuracy;
        hits++;
        Refresh();
    }

    public void ResetExample()
    {
        points = 0f;
        hits = 0;
        multiplier = ComboTracker.multiplierBase;
        totalAccuracy = 0f;
        Refresh();
    }

    private void Refresh()
    {
        float accuracy = hits > 0 ? totalAccuracy / hits : 0f;
        exampleScore.text = Mathf.RoundToInt(points).ToString();
        exampleAccuracy.text = hits > 0 ? Mathf.RoundToInt(accuracy * 100f) + "%" : "--";
        exampleHits.text = hits + " HAZARDS";
        exampleScore.color = scoring.GetScoreColor(points);
        exampleAccuracy.color = scoring.GetAccuracyColor(accuracy);
        float rating = scoring.GetRating(accuracy, hits);
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = theme.yellow;
            stars[i].SetFill(Mathf.Clamp01(rating - i), true);
        }
    }
}
