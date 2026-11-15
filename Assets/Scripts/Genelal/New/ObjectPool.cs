using System;
using System.Collections.Generic;
using XqLua;
using XqLua.Extension;

public class ObjectPool<T> : IDisposable where T : IDisposable
{
    private IObjectFactory<T> _factory = default;
    private Queue<T> _standbyPool = default;
    private List<T> _usedPool = default;
    private Disposables _disposables = default;

    public ObjectPool(IObjectFactory<T> factory, int size)
    {
        _factory = factory;
        _standbyPool = new Queue<T>();
        _usedPool = new List<T>();
        _disposables = new Disposables();

        CreatePool(size);
    }

    public void Dispose()
    {
        _standbyPool = null;
        _factory = null;
        _disposables.Dispose();
    }

    /// <summary>
    /// Poolからオブジェクトを取り出す
    /// Poolの生成数を超えている場合は取り出せない
    /// </summary>
    /// <returns></returns>
    public bool TryGetObject(out T instance)
    {
        bool hasInstance = _standbyPool.TryDequeue(out instance);

        if (!hasInstance)
        {
            return false;
        }

        _usedPool.Add(instance);

        instance = _factory.InitializeObject(instance);

        return true;
    }

    /// <summary>
    /// Poolからオブジェクトを取り出す
    /// Poolの生成数を超えている場合は新たに作り出して返す
    /// </summary>
    /// <returns></returns>
    public T ForcedGetObject()
    {
        T instance = default;
        while(!_standbyPool.TryDequeue(out instance))
        {
            AddPool(1);
        }

        _usedPool.Add(instance);
        instance = _factory.InitializeObject(instance);

        return instance;
    }

    /// <summary>
    /// 使い終わったオブジェクトを返す
    /// </summary>
    /// <param name="instance"></param>
    public void ReturnObject(T instance)
    {
        _usedPool.Remove(instance);
        _standbyPool.Enqueue(instance);
    }

    /// <summary>
    /// Poolを初期化し新しくPoolを作る
    /// </summary>
    /// <param name="size"></param>
    private void CreatePool(int size)
    {
        _standbyPool.Clear();

        AddPool(size);
    }

    /// <summary>
    /// 現在のPoolのオブジェクトを追加する
    /// </summary>
    /// <param name="count"></param>
    private void AddPool(int count)
    {
        for(int i = 0; i < count; i++)
        {
            T instance = _factory.GetNewObject(this).AddTo(_disposables);
            _standbyPool.Enqueue(instance);
        }
    }
}