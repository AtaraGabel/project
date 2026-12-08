using System;
namespace DO;
[Serializable]
public class DalDoesNotExistException : Exception
{
    public DalDoesNotExistException(string st) : base(st)
    {

    }
}
[Serializable]
public class DalAlreadyExistsException : Exception
{


    public DalAlreadyExistsException(string st) : base(st)
    {

    }
}
