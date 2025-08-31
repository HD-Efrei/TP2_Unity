using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Move_object : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb2D;
    [SerializeField]
    private float force = 10f;

    [SerializeField] private Animator animator;
    private static readonly int Flap = Animator.StringToHash("Flap");
    private static readonly int AnimBird = Animator.StringToHash("Animation_Bird");


    private bool jumpPressed = false;

    public bool isGameStarted = false;

    [SerializeField]
    private GameObject startText;

    private bool isGameOver = false;


    [SerializeField]
    private TMP_Text scoreText;
    private int score = 0;


    [SerializeField]
    private Renderer backgroundRenderer;   // MeshRenderer OU SpriteRenderer
    [SerializeField]
    private Material bgMatAt10;            // material nuit
    [SerializeField]
    private Material bgMatAt20;            // material jour

    [SerializeField]
    private RuntimeAnimatorController skinRouge;     // skin bird rouge
    [SerializeField]
    private RuntimeAnimatorController skinBleu;     //skin bird bleu

    private bool milestone10Done = false;
    private bool milestone20Done = false;


    [Header("Pipe materials")]
    [SerializeField]
    private Material pipeMatDefault;
    [SerializeField]
    private Material pipeMatAt10;    // (TuyauRouge)


    [SerializeField]
    private TMP_Text bestText;


    void Start()
    {
        //rb2D = GetComponent<Rigidbody2D>();
        rb2D.gravityScale = 0f;
        rb2D.simulated = false;
        Time.timeScale = 0f;

        if (startText)
        {
            startText.SetActive(true);
        }
        if (scoreText)
        {
            scoreText.text = "0";
        }
        if (bestText)
        {
            bestText.text = "Best: " + HighScore.BestScore;
        }

        #if UNITY_2023_1_OR_NEWER
            var table = UnityEngine.Object.FindFirstObjectByType<TableHighScore>(FindObjectsInactive.Include);
        #else
            var table = FindObjectOfType<TableHighScore>(true);
        #endif

        if (table) table.Refresh();

        SpawnBehavior.CurrentPipeMaterial = pipeMatDefault;

        #if UNITY_2023_1_OR_NEWER
            foreach (var pb in Object.FindObjectsByType<PillarBehaviour>(FindObjectsSortMode.None))
        #else
            foreach (var pb in FindObjectsOfType<PillarBehaviour>())
        #endif
            pb.SetMaterial(pipeMatDefault);
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }
        
        bool pressed = (Keyboard.current?.spaceKey.wasPressedThisFrame ?? false)
                    || (Gamepad.current?.buttonSouth.wasPressedThisFrame ?? false);

        if (pressed)
        {
            if (!isGameStarted)
            {
                Time.timeScale = 1f;
                isGameStarted = true;
                rb2D.simulated = true;
                rb2D.gravityScale = 1f;
                if (startText)
                {
                    startText.SetActive(false); // masquer le message
                }
        }
            jumpPressed = true;
            if (animator)
            {
                var st = animator.GetCurrentAnimatorStateInfo(0);
                if (st.IsName("Animation_Bird"))
                    animator.Play(AnimBird, 0, 0f);   // redémarre l'anim
                else
                    animator.SetTrigger(Flap);
            }

        }

    }

    private void FixedUpdate()
    {
        if (jumpPressed)
        {
            jumpPressed = false;
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, 0f);
            rb2D.AddForce(Vector2.up * force);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //GameOver
        Debug.Log("Collision");
        if (isGameOver)
        {
            return;
        }
        isGameOver = true;

        HighScore.Submit(score);
        if (bestText)
        {
            bestText.text = "Best : " + HighScore.BestScore;
        }

        #if UNITY_2023_1_OR_NEWER
            var table = UnityEngine.Object.FindFirstObjectByType<TableHighScore>(FindObjectsInactive.Include);
        #else
            var table = FindObjectOfType<TableHighScore>(true);
        #endif

        if (table) table.Refresh();

        rb2D.linearVelocity = Vector2.zero;
        Time.timeScale = 0f;
    }
    public void AddScore(int amount = 1)
    {
        score += amount;
        if (scoreText)
        {
            scoreText.text = score.ToString();
        }

        if (bestText && score > HighScore.BestScore)
        {
            bestText.text = "Best : " + score;
        }

        if (!milestone10Done && score >= 10)
        {
            milestone10Done = true;
            ApplySkin(skinRouge);
            ChangePipeMaterial(pipeMatAt10);
        }
        if (!milestone20Done && score >= 22)
        {
            milestone20Done = true;
            ApplySkin(skinBleu);
            ChangeBackground(bgMatAt20);
        }
    }

    private void ApplySkin(RuntimeAnimatorController ctrl)
    {
        if (!animator || !ctrl) return;
        animator.runtimeAnimatorController = ctrl;
        animator.Rebind();
        animator.Update(0f);
    }

    private void ChangeBackground(Material mat)
    {
        if (backgroundRenderer && mat)
            backgroundRenderer.material = mat;
    }

    private void ChangePipeMaterial(Material m)
    {
        SpawnBehavior.CurrentPipeMaterial = m;

        #if UNITY_2023_1_OR_NEWER
            foreach (var pb in Object.FindObjectsByType<PillarBehaviour>(FindObjectsSortMode.None))
        #else
            foreach (var pb in FindObjectsOfType<PillarBehaviour>())
        #endif
            pb.SetMaterial(m);
    }

}