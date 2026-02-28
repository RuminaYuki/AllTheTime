using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class KnockbackSystem
{
    private float hitDirectionForce = 5f;
    private float constForce = 0;
    private float maxDistance = 3;
    private float inputForce = 2f;
    private float knockbackDuration = 0.25f;

    private Rigidbody2D rb;
    private MonoBehaviour coroutineHost;

    private Coroutine knockbackCoroutine;
    public bool IsBeingKnockedBack { get; private set; } = false;

    public KnockbackSystem(Rigidbody2D rb, MonoBehaviour coroutineHost,
        float hitDirectionForce = 5f,
        float maxDistance = 3,
        float knockbackDuration = 0.25f,
        float inputForce = 2f,
        float constForce = 0f)
    {
        this.rb = rb;
        this.coroutineHost = coroutineHost;
        this.hitDirectionForce = hitDirectionForce;
        this.maxDistance = maxDistance;
        this.knockbackDuration = knockbackDuration;
        this.inputForce = inputForce;
        this.constForce = constForce;
    }

    private IEnumerator KnockbackAction(Vector2 hitDirection, Vector2 constForceDirection, Vector2 inputDirection)
    {
        IsBeingKnockedBack = true;

        Vector2 startPos = rb.position;
        Vector2 _knockbackForce;
        Vector2 _hitForce = hitDirection * hitDirectionForce;
        Vector2 _constForce = constForceDirection * constForce;

        float _elapsedTime = 0f;
        while (_elapsedTime < knockbackDuration)
        {
            _elapsedTime += Time.fixedDeltaTime;
            _knockbackForce = _hitForce + _constForce;

            if (inputDirection != Vector2.zero)
            {
                _knockbackForce += inputDirection * inputForce;
            }  

            rb.velocity = _knockbackForce;

            if (Vector2.Distance(startPos, rb.position) >= maxDistance)
            {
                rb.velocity = Vector2.zero;
                break;
            }
            yield return new WaitForFixedUpdate();
        }

        IsBeingKnockedBack = false;
    }

    public void CallKnockback(Vector2 hitDirection, Vector2 constForceDirection, Vector2 inputDirection)
    {
        knockbackCoroutine = coroutineHost.StartCoroutine(KnockbackAction(hitDirection, constForceDirection, inputDirection));
    }
}
