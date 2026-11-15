using UnityEngine;
using XqLua;

public class PlayerBulletFactory : IObjectFactory<PlayerBullet>
{
    private PlayerBulletData _bulletData = default;
    private PlayerBullet _bullet = default;

    public PlayerBulletFactory(PlayerBulletData bulletData, PlayerBullet bullet)
    {
        _bulletData = bulletData;
        _bullet = bullet;
    }

    public PlayerBullet GetNewObject(ObjectPool<PlayerBullet> pool)
    {
        PlayerBullet instance = MonoBehaviour.Instantiate(_bullet);

        instance.OnCollect += pool.ReturnObject;

        return instance.Initialize(_bulletData);
    }

    public PlayerBullet InitializeObject(PlayerBullet bullet)
    {
        bullet = bullet.Initialize(_bulletData);

        return bullet;
    }
}