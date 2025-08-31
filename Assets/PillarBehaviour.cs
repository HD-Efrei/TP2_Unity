using UnityEngine;

public class PillarBehaviour : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    //changer material tuyaux
    private MeshRenderer mr;

    void Awake()
    {
        mr = GetComponent<MeshRenderer>();
    }

    public void SetMaterial(Material mat)
    {
        if (mr) mr.material = mat;
    }
    //

    private void Start()
    {
        Destroy(gameObject, 6f);
    }
    void Update()
    {
       transform.position += Vector3.left * Time.deltaTime * speed;
    }
}
