

using System;

namespace GreenRock.TimeWarp.Common.Exceptions
{
    public class UnityArgumentEmptyException : ArgumentException
    {
        public UnityArgumentEmptyException() : base("An argument was not set in the editor.") { }
        public UnityArgumentEmptyException(string argumentName) : base(argumentName + " was not set in the editor.") { }
    }
}