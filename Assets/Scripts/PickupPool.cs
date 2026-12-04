using System.Collections.Generic;
using UnityEngine;

// make once, move after
public class PickupPool : MonoBehaviour
{
    [SerializeField] PickupSpin prefab;
    [SerializeField] int prewarm = 12;

    readonly Stack<PickupSpin> free = new Stack<PickupSpin>(32);

    void Start()
    {
        for (int i = 0; i < prewarm; i++) free.Push(Make());
    }

    public PickupSpin Rent(Vector3 position)
    {
        PickupSpin item = free.Count > 0 ? free.Pop() : Make();
        item.transform.SetPositionAndRotation(position, prefab.transform.rotation);
        item.gameObject.SetActive(true);
        return item;
    }

    public void Return(PickupSpin item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }

    PickupSpin Make()
    {
        PickupSpin item = Instantiate(prefab, transform);
        item.gameObject.SetActive(false);
        return item;
    }
}
