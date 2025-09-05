using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShortcutManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityStandardAssets.CrossPlatformInput;


public class PlayerController : MonoBehaviour
{
    [SerializeField] float runSpeed = 5f; //running speed of player in SerializeField
    [SerializeField] float jumpSpeed = 7f; //JumpingSpeed or STRENGTH of player in SerializeField
    [SerializeField] float climbingSpeed = 30f; //climbing speed of player in SerializeField
    [SerializeField] private Animator Arrow;
    [SerializeField] private Animator Arrow2;

    Rigidbody2D myRigidBody2D; //The body of the player
    Animator myAnimator; //The animation connected for the player to do movements when controlling
    BoxCollider2D myBoxCollider2D; //Collider or hitbox of player
    PolygonCollider2D myPlayersFeet; // honestly these are nothing smhsmh

    public Transform spawnPoint;




    void Start()
    {
        myRigidBody2D = GetComponent<Rigidbody2D>();  //Get the component which is rigidbody, animations
        myAnimator = GetComponent<Animator>();        //and colliders to the game when it started
        myBoxCollider2D = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        Run();  // calling em
        Jump();
        Climb();
        Respawn();
        ArrowTrigger();
    }
    private void Climb() //method for climbing
    {
        if (myBoxCollider2D.IsTouchingLayers(LayerMask.GetMask("Climbing"))) // IsTouchingLayers to activate it by the layermask which u will get the mask of "Climbing" from the name of layer
        {
            float controlThrow = CrossPlatformInputManager.GetAxis("Vertical"); //automatically put controls for the player to move when climbing (up and down)
            Vector2 climbingVelocity = new Vector2(myRigidBody2D.linearVelocity.x, controlThrow * climbingSpeed); // Getting the vector velocity of climbing and times it to the movement of player
            myRigidBody2D.linearVelocity = climbingVelocity; //The rigidbody's velocity is equal to the climbing velocity
            bool isClimbing = Math.Abs(controlThrow) > 0f; //If it was detected that the absolute controlthrow (the movement of player within the plane whether that be negative or positive) is more than 0 then the animation shall be initiated. 
            myAnimator.SetBool("Climbing", isClimbing); //Activate the climbing animation
        }
        else
        {
            myAnimator.SetBool("Climbing", false); //Deactivate climbing animation
        }
    }

    private void Jump() //method for jumping
    {
        if (!myBoxCollider2D.IsTouchingLayers(LayerMask.GetMask("Ground"))) // IsTouchingLayers to activate it by the layermask which u will get the mask of "Ground" from the name of layer
        {
            return; // reminder that the player has touched the ground or else it stops
        }
        bool isJumping = CrossPlatformInputManager.GetButtonDown("Jump"); //so it doesnt double jump in midair so this if will be only activated if the ground is touched

        if (isJumping)
        {
            Vector2 jumpVelocity = new Vector2(myRigidBody2D.linearVelocity.x, jumpSpeed); //jumpspeed of player
            myRigidBody2D.linearVelocity = jumpVelocity;
        }
    }

    private void Run() //method for running
    {
        float controlThrow = CrossPlatformInputManager.GetAxis("Horizontal"); //automatically put controls for the player to move when running (a, d, left, right)
        Vector2 playerVelocity = new Vector2(controlThrow * runSpeed, myRigidBody2D.linearVelocity.y);
        myRigidBody2D.linearVelocity = playerVelocity;

        FlipSprite(); //method when running, the sprite flips (calls)
        ChangingToRunningState(); //calls of running animation

        void ChangingToRunningState()
        {
            bool runningHorizontally = Mathf.Abs(myRigidBody2D.linearVelocity.x) > Mathf.Epsilon; //mathf epsilon means any value of number + isang katutak na decimals 
            myAnimator.SetBool("Running", runningHorizontally); //running animation, when the player stops, the bool will automatically turn it off.
        }
    }

    private void FlipSprite()
    {
        bool runningHorizontally = Mathf.Abs(myRigidBody2D.linearVelocity.x) > Mathf.Epsilon;

        if (runningHorizontally)
        {
            transform.localScale = new Vector2(Mathf.Sign(myRigidBody2D.linearVelocity.x), 1f); //i honestly dont know basta magfliflip siya

        }
    }
    private void Respawn()
    {
        if (myBoxCollider2D.IsTouchingLayers(LayerMask.GetMask("Obstacle")))
        {
            transform.position = spawnPoint.position;
        }
    }
    private void ArrowTrigger()
    {
        if (myBoxCollider2D.IsTouchingLayers(LayerMask.GetMask("TriggerTiles")))
        {
            Arrow.SetTrigger("Triggered");
        }
        if (myBoxCollider2D.IsTouchingLayers(LayerMask.GetMask("TriggerTiles2")))
        {
            Arrow2.SetTrigger("Triggered");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Vector2 respawnPoint;
        if (collision.transform.CompareTag("NextLevel"))
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
            respawnPoint = transform.position;
        }
        else if (collision.transform.CompareTag("PreviousLevel"))
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex - 1);
            respawnPoint = transform.position;
        }

    }

}
