using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class FinalFeedbackChecks
{
    public static void Run()
    {
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var guide = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<ScoringGuide>(true)).Single();
        var scoreText = (Text)typeof(ScoringGuide).GetField("exampleScore", flags).GetValue(guide);
        var accuracyText = (Text)typeof(ScoringGuide).GetField("exampleAccuracy", flags).GetValue(guide);
        var root = new GameObject("Score check");
        var tracker = root.AddComponent<ComboTracker>();
        var score = root.AddComponent<ScoreManager>();
        var obstacle = root.AddComponent<DuckObstacle>();
        var compile = typeof(ScoreManager).GetMethod("CompileScore", flags);
        var scoreAction = (UnityAction<float,float>)Delegate.CreateDelegate(typeof(UnityAction<float,float>), score, compile);
        tracker.OnScoreReady -= scoreAction;
        tracker.OnScoreReady += scoreAction;
        var resolve = typeof(ComboTracker).GetMethod("HandleResolved", flags);
        guide.ResetExample();
        foreach (float accuracy in new float[] {1, .5f, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, .5f, 0})
        {
            resolve.Invoke(tracker, new object[] {obstacle, accuracy > 0 ? ObstacleResult.Success : ObstacleResult.Missed, accuracy});
            guide.AddHit(accuracy);
            if (scoreText.text != Mathf.RoundToInt(score.score).ToString() ||
                accuracyText.text != Mathf.RoundToInt(score.AverageAccuracy * 100f) + "%")
                throw new Exception("Simulator differs from the live scoring path at hazard " + score.ResolvedObstacles);
            if (score.ResolvedObstacles == 3 && Mathf.RoundToInt(score.score) != 170)
                throw new Exception("Expected 170 points after perfect, half, miss.");
        }
        guide.ResetExample();
        if (scoreText.text != "0" || accuracyText.text != "--") throw new Exception("Simulator reset failed");
        var records = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<LevelRecordResults>(true)).Single();
        var sample = new LevelRecords.UpdateResult();
        sample.record = new LevelRecords.Record { completed = true, bestScore = 7010, bestAccuracy = .58231f };
        records.Present(sample);
        foreach (var label in new [] { records.bestScore, records.bestAccuracy })
        {
            if (label.transform.parent.GetComponent<Image>().enabled || label.text.Contains("\n") ||
                label.preferredWidth > label.rectTransform.rect.width || label.preferredHeight > label.rectTransform.rect.height)
                throw new Exception("Record row does not fit: " + label.text);
        }
        Debug.Log("FINAL_RECORD_ROWS_PASS");
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log("FINAL_SCORE_PARITY_PASS 16 judgments including combo cap, break and reset");
    }
}
