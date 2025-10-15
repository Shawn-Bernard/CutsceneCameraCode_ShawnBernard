using UnityEditor;
using UnityEngine;

public class TriggerEvent : MonoBehaviour
{
    [SerializeField] string text;

    [SerializeField] Cutscene cutscene;

    [SerializeField] GameObject camera;

    Vector3 lastPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trigger hit");
            //GameManager.instance.GameStateManager.SwitchStates(GameManager.instance.GameStateManager.gameoverState);
            cutscene.SetCamera(camera);
            cutscene.MoveToPoint();
        }
    }

    private void OnDrawGizmos()
    {
        for (int i = 0; i < cutscene.positions.Count; i++)
        {
            Vector3 waypoint = cutscene.positions[i];

            Gizmos.color = Color.green;

            Gizmos.DrawLine(waypoint, lastPosition);

            Gizmos.color = Color.red;

            Gizmos.DrawCube(waypoint, camera.transform.localScale);

            Handles.Label(new Vector3(waypoint.x, waypoint.y + 2, waypoint.z), text + (i + 1));

            lastPosition = cutscene.positions[i];
        }
    }
}
