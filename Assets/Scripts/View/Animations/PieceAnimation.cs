using Hex.View;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hex.Model;

namespace Chess.View.Animations
{
    public class PieceAnimation : MonoBehaviour
    {
        private Coroutine _flipCoroutine;

        public PieceView pieceView;

        private Vector3 startRotation, startPosition;

        void Start()
        {
            pieceView = GetComponent<PieceView>();
            
            pieceView.Piecemodel.Flipped += PieceModel_Flip;

            startPosition = transform.position;
            startRotation = transform.localEulerAngles;
        }
        private void PieceModel_Flip(object sender, EventArgs e)
        {
            if (_flipCoroutine != null)
            {
                StopCoroutine(_flipCoroutine);
            }
                

            _flipCoroutine = StartCoroutine(FlipPiece(transform.localEulerAngles));
        }
        IEnumerator FlipPiece(Vector3 startRotation)
        {
            Vector3 endRotation = new Vector3(startRotation.x + 180, startRotation.y, startRotation.z);
            Vector3 endPos = new Vector3(transform.position.x, startPosition.y + 2, transform.position.z);

            float animationSpeed = 5;
            //Move Up
            float timer = 0f;
            while (timer < 1f)
            {
                timer = UpdateAnimationTimer(timer, animationSpeed);
                transform.position = Vector3.Lerp(startPosition, endPos, timer);
                yield return null;
            }
            timer = 0f;
            while (timer < 1f)
            {
                timer = UpdateAnimationTimer(timer, animationSpeed);
                transform.localEulerAngles = Vector3.Lerp(startRotation, endRotation, timer);
                yield return null;
            }
            //Move down
            timer = 0f;
            while (timer < 1f)
            {
                timer = UpdateAnimationTimer(timer, animationSpeed);
                transform.position = Vector3.Lerp(endPos, startPosition, timer);
                yield return null;
            }

        }
        float UpdateAnimationTimer(float currentTime, float animationSpeed)
        {
            return currentTime += Time.deltaTime * animationSpeed;
        }
    }
}
