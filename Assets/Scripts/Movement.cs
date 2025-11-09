using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class Movement  : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;

    private void Update()
    {
        movement();
    }

    private void movement()
    {
        
        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 direction = new Vector3(horizontal, 0f, 0f );


        transform.Translate(direction * (moveSpeed * Time.deltaTime), Space.World);
    }



}