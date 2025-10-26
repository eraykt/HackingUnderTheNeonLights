using System.Collections.Generic;

[System.Serializable]
public class ListWrapper<T>
{
    public List<T> list;

    public static ListWrapper<T> WrapList(List<T> list)
    {
        return new ListWrapper<T> { list = list };
    }

    public static List<T> UnwrapList(ListWrapper<T> list)
    {
        return list.list;
    }
}
