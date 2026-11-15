using System;

public interface IObjectFactory<T> where T : IDisposable
{
    public T GetNewObject(ObjectPool<T> pool);
    public T InitializeObject(T Tobject);
}