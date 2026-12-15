using UnityEngine;

public class MainCamera : MonoBehaviour
{
    [SerializeField] private GameObject _Target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(_Target.transform.position.x, _Target.transform.position.y + 2f, _Target.transform.position.z + -10f);
    }
}
