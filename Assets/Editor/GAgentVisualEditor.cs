using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(GAgentVisual))]
[CanEditMultipleObjects]
public class GAgentVisualEditor : Editor
{
    public override bool RequiresConstantRepaint() { return true; }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        serializedObject.Update();

        GAgentVisual visual = (GAgentVisual)target;
        GAgent agent = visual.thisAgent != null ? visual.thisAgent : visual.GetComponent<GAgent>();
        if (agent == null) return;

        GUILayout.Label("Name: " + agent.name);
        GUILayout.Label("Current Action: " + (agent.currentAction != null ? agent.currentAction.actionName : ""));
        GUILayout.Label("Actions: ");
        foreach (GAction a in agent.actions)
        {
            if (a == null) continue;
            string pre = "";
            string eff = "";
            if (a.preconditions != null)
                foreach (KeyValuePair<string, int> p in a.preconditions) pre += p.Key + ", ";
            if (a.effects != null)
                foreach (KeyValuePair<string, int> e in a.effects) eff += e.Key + ", ";
            GUILayout.Label("==== " + a.actionName + "(" + pre + ")(" + eff + ")");
        }
        GUILayout.Label("Goals: ");
        foreach (KeyValuePair<SubGoal, int> g in agent.goals)
        {
            GUILayout.Label("---: ");
            foreach (KeyValuePair<string, int> sg in g.Key.sgoals)
                GUILayout.Label("===== " + sg.Key);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
