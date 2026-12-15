using UnityEngine;

public class BGItem : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] GameObject prefab;

    private float x;

    void Start()
    {
        Instantiate(prefab, transform);
        x = transform.position.x;
    }

    public void Initialize(GameObject prefab)
    {
        this.prefab = prefab;
    }
    
    void Update()
    {
        Debug.Log("UPDATE");
        Debug.Log(transform.position.x);
        Debug.Log(transform.position.y);
        transform.position = new Vector3(x, transform.position.y + Time.deltaTime * speed, transform.position.z);    
    }

    private void OnBecameInvisible(){
        // Destroy(gameObject);
    }
}
