using UnityEngine;

// Mostra no Inspector o estado do agente GOAP (nome, ação atual, ações e objetivos).
public class GAgentVisual : MonoBehaviour
{
    public GAgent thisAgent;

    void Start()
    {
        if (thisAgent == null)
            thisAgent = GetComponent<GAgent>();
    }
}
