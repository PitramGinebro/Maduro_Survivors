//using UnityEngine;

//public class PlayerAnimator : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        am = GetComponent<Animator>();
//        pm = GetComponent<Animator>();
//        sr = GetComponent<Animator>();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (pm.moveDir.x != 0 || pm.moveDir.y != 0)
//        {
//            am.SetBool("Move", true);

//            SpriteDirectionChecker();
//        }
//        else 
//        { 
//            am.SetBool("Move", true);
//        }
//    }

//    void SpriteDirectionChecker()
//    {
//        if (print,moveDir.x < 0)
//        {
//            sr.flipX = true;
//        }
//        else
//        {
//            sr.flipX = false;
//        }
//    }
//}
