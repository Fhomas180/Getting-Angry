using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//https://www.youtube.com/watch?v=zfUCf7_-dMs - For Mouse Logic
//https://www.youtube.com/watch?v=5bSyIuMEjXE - For making a cursor
public class MouseInputs : MonoBehaviour
{
    [Header("Player Data")]
    [SerializeField] private Texture2D cursorTextureDefault;
    [SerializeField] private Vector2 clickPosition = Vector2.zero;

    private void Start()
    {
        Cursor.SetCursor(cursorTextureDefault, clickPosition, CursorMode.Auto);

    }
    // Update is called once per frame
    void Update()
    {
        //Left Click
        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log("LEFT IS CLICKED");
            //Debug.Log(Input.mousePosition);
            //Debug.Log(Camera.main.ScreenToWorldPoint(Input.mousePosition));
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                FlowerPotLogic potTarget = hit.collider.GetComponent<FlowerPotLogic>();
                if (potTarget != null)
                {
                    potTarget.StartFalling();
                }
            }

        }
        //Right Click
        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("RIGHT IS CLICKED");
        }
        //Middle Click
        if (Input.GetMouseButtonDown(2))
        {
            Debug.Log("MIDDLE MOUSE IS CLICKED");
        }
      

    }
}
