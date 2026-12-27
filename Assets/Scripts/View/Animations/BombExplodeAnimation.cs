using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombExplodeAnimation : MonoBehaviour
{
    private Coroutine _flipCoroutine;
    private Vector3 startScale;

    private void Start()
    {
        BombView bombView = gameObject.GetComponent<BombView>();
        bombView.BombModel.ExplodeBomb += Bomb_Explode;

        startScale = transform.localScale;
    }

    private void Bomb_Explode(object sender, EventArgs e)
    {
        if (_flipCoroutine != null)
        {
            StopCoroutine(_flipCoroutine);
        }


        _flipCoroutine = StartCoroutine(ExplodeBomb(startScale));
    }
    IEnumerator ExplodeBomb(Vector3 startScale)
    {
        Vector3 endScale = new Vector3(startScale.x + 10, startScale.y + 10, startScale.z + 10);
        Vector3 firstEndScale = new Vector3(startScale.x + 1.4f, startScale.y + 1.4f, startScale.z + 1.4f);

        float animationSpeed = 5;
        //Move Up
        float timer = 0f;
        while (timer < 1f)
        {
            timer = UpdateAnimationTimer(timer, animationSpeed);
            transform.localScale = Vector3.Lerp(startScale, firstEndScale, timer);
            yield return null;
        }
        timer = 0f;
        while (timer < 1f)
        {
            timer = UpdateAnimationTimer(timer, animationSpeed);
            transform.localScale = Vector3.Lerp(firstEndScale, startScale, timer);
            yield return null;
        }
        timer = 0f;
        while (timer < 1f)
        {
            timer = UpdateAnimationTimer(timer, animationSpeed * 5);
            transform.localScale = Vector3.Lerp(startScale, endScale, timer);
            yield return null;
        }
        //Move down
        timer = 0f;
        while (timer < 1f)
        {
            timer = UpdateAnimationTimer(timer, animationSpeed);
            transform.localScale = Vector3.Lerp(endScale, startScale, timer);
            yield return null;
        }

    }
    float UpdateAnimationTimer(float currentTime, float animationSpeed)
    {
        return currentTime += Time.deltaTime * animationSpeed;
    }
}
