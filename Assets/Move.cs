using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed = 1f;
    public CharacterController controller;
    // Update is called once per frame
    void Update()
    {
        float ngang = Input.GetAxis("Horizontal");
        Vector2 huong = new Vector2(ngang, 0);
        controller.SimpleMove(huong);
    }
}
