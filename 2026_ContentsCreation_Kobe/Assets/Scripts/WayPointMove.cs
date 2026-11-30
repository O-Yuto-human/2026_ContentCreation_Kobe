using UnityEngine;
using UnityEngine.AI;

public class WayPointMove : MonoBehaviour
{

    [SerializeField]
    public Transform[] CheckPoints;

    [SerializeField]
    public float speed = 2.0f;
   
   
    private int currentPoint = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void ParentMove()
    {
       
        

        if (CheckPoints.Length == 0)
            return;

        
        

        if (Vector3.Distance(transform.position, CheckPoints[currentPoint].position) < 0.1f)
        {


            currentPoint++;

            
            if (currentPoint >= CheckPoints.Length)
            {
                currentPoint = 0;
            }
        }

    }
   
}
