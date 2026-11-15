using System;
using XqLua;

public interface IPooledObject<T> : IDisposable
{
    public event Action<T> OnCollect;
}