using System;
using UnityEngine;

public class PlayerBullet : MonoBehaviour, IPooledObject<PlayerBullet>
{
    private PlayerBulletData _bulletData = default;

    public event Action<PlayerBullet> OnCollect = delegate { };

    private float _elapsedTime = 0.0f;
    private bool _wasActivated = false;

    public PlayerBullet Initialize(PlayerBulletData data)
    {
        _bulletData = data;

        return this;
    }

    public void Dispose()
    {
        OnCollect = null;
    }

    private void Update()
    {
        if (!_wasActivated)
        {
            return;
        }

        float deltaTime = Time.deltaTime;

        Vector2 moveDirection = transform.up * _bulletData.MoveSpeed * deltaTime;
        Debug.Log("MoveSpeed" + _bulletData.MoveSpeed + "Forward" + transform.up);

        transform.Translate(moveDirection);
        _elapsedTime += deltaTime;
        
        if(_elapsedTime >= _bulletData.LifeTime)
        {
            Dissappearance();
        }
    }

    private void Dissappearance()
    {
        _wasActivated = false;
        gameObject.SetActive(false);

        //OnCollect.Invoke(this);
    }

    public void Rotate(Quaternion rotation)
    {
        transform.rotation = rotation;
    }

    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }

    /// <summary>
    /// èoåª
    /// </summary>
    public void Appearance()
    {
        gameObject.SetActive(true);
        _wasActivated = true;   
    }
}