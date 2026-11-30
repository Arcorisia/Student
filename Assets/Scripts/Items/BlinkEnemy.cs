using System.Collections;
using UnityEngine;

public class BlinkEnemy : MonoBehaviour, IDamagable
{
    [SerializeField] Collider2D enemyCollider;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Color hitColor;
    [SerializeField] Color transparent;
    [SerializeField] float blinkWait;
    [SerializeField] int blinkTimes;

    public void Damage(int direction)
    {
        StartCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        enemyCollider.enabled = false;
        spriteRenderer.color = hitColor;

        for (int i = 0; i < blinkTimes; i++)
        {
            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = hitColor;

            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = transparent;

            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = hitColor;

            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = transparent;
        
            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = hitColor;

            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = transparent;

            gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = hitColor;

            gameObject.SetActive(false);
            yield return new WaitForSeconds(blinkWait);
            spriteRenderer.color = transparent;
           
        }

        spriteRenderer.color = Color.white;
        enemyCollider.enabled = true;
    }
}
