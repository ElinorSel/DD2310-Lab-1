using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Snake : MonoBehaviour
{


 //allows us to see and change variables in the editor witohout making them public
    [SerializeField] private float moveTimer;
    [SerializeField] private GameObject tailSegmentPrefab;
    [SerializeField]
    private float difficultyIncreaseTimeInterval = 5.0f;
    [SerializeField]
    private float minMoveTimeInterval = 0.01f;
    [SerializeField]
    private float difficultyIncreaseStep = 0.005f;
    [SerializeField]
    private int score = 0;
    [SerializeField]
    private float elapsedTime = 0.0f;

    private float moveTimeInterval = 0.2f;
    private List<Transform> tailSegmentTransforms = new List<Transform>();
    private Vector2 direction = new Vector2(0,0); // changed this to (0,0) rather than up so the snake dont go flying up

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(IncreaseDifficulty());
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        bool hasTail = tailSegmentTransforms.Count > 0;
        if (Input.GetKeyDown(KeyCode.W) && (direction != Vector2.down || !hasTail))
        {
            direction = Vector2.up;
        }
        else if (Input.GetKeyDown(KeyCode.S) && (direction != Vector2.up || !hasTail))
        {
            direction = Vector2.down;
        }
        else if (Input.GetKeyDown(KeyCode.D) && (direction != Vector2.left || !hasTail))
        {
            direction = Vector2.right;
        }
        else if (Input.GetKeyDown(KeyCode.A) && (direction != Vector2.right || !hasTail))
        {
            direction = Vector2.left;
        }
    }

    void FixedUpdate()
    {
        //only more if the apropreate amount of time has passed
        moveTimer += Time.deltaTime; 
        if (moveTimer >= moveTimeInterval)
        {
            Move();
            moveTimer = 0;
        }
    }

    
    private void Move()
    {
        Vector3 previousPosition = this.transform.position;
        this.transform.position += (Vector3)direction;  // (Vector3) is type casting to vector 3 aka (x,y,0) in this case

        for (int i = 0; i < tailSegmentTransforms.Count; i++)
        {
            Vector3 tempPosition = tailSegmentTransforms[i].position;
            tailSegmentTransforms[i].position = previousPosition;
            previousPosition = tempPosition;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Collided with {other.gameObject.name}");
        if(other.CompareTag("Food")) // faster, safer than other.tag == "Food" will errors if no tag exists due 2 misspelling
        {
            Extend();
            //destroy/remove food game object that's collided
            Destroy(other.gameObject);
            FindFirstObjectByType<FoodSpawner>().SpawnFood();
            score++;
        }
         else if (other.CompareTag("Barrier"))
        {
            EndGame();
        }
    }

    private void Extend()
    {
        Vector3 tailSegmentPosition = new Vector3(0,0,0);

        if (tailSegmentTransforms.Count == 0)
        {
            tailSegmentPosition = this.transform.position - (Vector3)direction;
        }
        else
        {
            Transform lastTailSegmentPosition = tailSegmentTransforms[tailSegmentTransforms.Count - 1];
            tailSegmentPosition = lastTailSegmentPosition.position;
        }

        GameObject newTailSegment = Instantiate(tailSegmentPrefab, tailSegmentPosition, Quaternion.identity); 
        tailSegmentTransforms.Add(newTailSegment.transform); //track the newly instansiated body segment
    }
     private void EndGame()
    {
        Debug.Log("Game is over");
        GameManager.Instance.ShowScore(score, elapsedTime);
    } 

    IEnumerator IncreaseDifficulty()
    {
        while (moveTimeInterval > minMoveTimeInterval)
        {

            yield return new WaitForSeconds(difficultyIncreaseTimeInterval);
            moveTimeInterval = Mathf.Max(moveTimeInterval - difficultyIncreaseStep, minMoveTimeInterval);
            Debug.Log("<size=15><color=red><b>Warning:</b></color></size> Increased difficulty:" + moveTimeInterval);
        }
    }
}
