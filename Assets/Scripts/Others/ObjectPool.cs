using System.Collections.Generic;
using UnityEngine;

// T pot ser qualsevol tipus, sempre que hereti de Component
public class Pool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Stack<T> available = new Stack<T>();

    public Pool(T prefab, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;
    }

    public T Get(Vector3 position, Quaternion rotation)
    {
        if (available.Count > 0)
        {
            T item = available.Pop();
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            return item;
        }

        return Object.Instantiate(prefab, position, rotation, parent);
    }

    public void Push(T item)
    {
        item.gameObject.SetActive(false);
        available.Push(item);
    }
}