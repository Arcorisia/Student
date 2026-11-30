using UnityEngine;

public class KeyCounter : MonoBehaviour
{
    int keysDestroyed;
    int keyList {get; set; }

    void OnEnable()
    {
        GameEvents.OnTargetDestroyed += TargetDestroyedHandler;
    }

    void OnDisable()
    {
        GameEvents.OnTargetDestroyed -= TargetDestroyedHandler;
    }

    void TargetDestroyedHandler(GameItem gameItem)
    {
        if (gameItem == GameItem.Key)

        Debug.Log($"Evento recibido: {gameItem}");

        {
            keyList++;
            Debug.Log($"Llaves obtenidas: {keyList}");
        
            keysDestroyed++;
            Debug.Log($"Llaves destruidas: {keysDestroyed}");
           
        }


         
    }
}
