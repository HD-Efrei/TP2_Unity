using UnityEngine;

public class Score : MonoBehaviour
{
    public bool onlyIfZisZero = true;

    Transform player;
    Move_object logic;
    bool scored;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player) logic = player.GetComponent<Move_object>();
    }

    void Update()
    {
        if (scored || player == null || logic == null || !logic.isGameStarted) return;
        if (onlyIfZisZero && Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, 0f)) > 0.5f) return;
        if (transform.position.x < player.position.x) { scored = true; logic.AddScore(1); }
    }
}
