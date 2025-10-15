using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "CutsceneObject", menuName = "ScriptableObject/Cutscene")]
public class Cutscene : ScriptableObject
{
    [SerializeField] GameObject _camera;

    public List<Vector3> positions = new List<Vector3>();

    public int speed;
    
    public void SetCamera(GameObject camera)
    {
        _camera = camera;
    }
    public void MoveToPoint()
    {
        Debug.Log("Move to position method called");
        for (int i = 0; i < positions.Count; i++)
        {
            Vector3 Position = positions[i];

            _camera.transform.position = Position;

            if (_camera.transform.position == Position)
            {
                Debug.Log("camera has hit the position");
            }
        }
    }

}
