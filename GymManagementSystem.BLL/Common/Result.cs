using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Common
{
    public sealed record Result (bool success,string? error = null,ResultKind Kind=ResultKind.Ok)
    {
        public static Result Ok() => new(true);
        public static Result Faild(string error , ResultKind kind = ResultKind.Faild) => new(false,error,kind);
        public static Result NotFound(string error ="Not Found") => new(false,error,ResultKind.NotFound);
        public static Result ValidationError(string error) => new(false,error,ResultKind.ValidationError);

    }

    public sealed record Result<T>(bool success, T? value, string? error = null, ResultKind Kind = ResultKind.Ok) 
    {
        public static Result<T> Ok(T value) => new Result<T>(true , value);
        public static Result<T> Faild(string error) => new(false , default , error , ResultKind.Conflict);
        public static Result<T> NotFound(string error = "NotFound") => new Result<T>(false, default, error, ResultKind.NotFound);
    }

   
}

