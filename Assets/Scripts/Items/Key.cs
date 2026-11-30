using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour, IDamagable
{
    [SerializeField] float scaleFactor;
    [SerializeField] float minScale;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] List<Color> colors;

    int indexColor = 0;

    public void Damage(int direction)
    {
        Vector3 scale = transform.localScale;
        scale -= Vector3.one * scaleFactor;
        transform.localScale = scale;

       // if (transform.localScale.x < minScale)
        //{
        //    Destroy(gameObject);
          //  GameEvents.TargetDestroyed(GameItem.Key);
        //}

        if (indexColor >= colors.Count)
        {
            Destroy(gameObject);
            GameEvents.TargetDestroyed(GameItem.Gem);
            return;
        }

        spriteRenderer.color = colors[indexColor];
        indexColor++;


    }
}
