namespace NetNewsWire.Windows.Models.Parsing;

/// <summary>
/// 通用结果模式类
/// 用于封装操作结果，支持成功和失败两种状态
/// </summary>
/// <typeparam name="T">结果值类型</typeparam>
public class Result<T>
{
    /// <summary>
    /// 操作是否成功
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// 操作是否失败
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// 结果值（成功时有效）
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// 错误消息（失败时有效）
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// 异常对象（失败时可能包含）
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// 私有构造函数
    /// </summary>
    private Result(bool isSuccess, T? value, string? error, Exception? exception)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Exception = exception;
    }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    /// <param name="value">结果值</param>
    /// <returns>成功结果</returns>
    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null, null);
    }

    /// <summary>
    /// 创建失败结果
    /// </summary>
    /// <param name="error">错误消息</param>
    /// <returns>失败结果</returns>
    public static Result<T> Failure(string error)
    {
        return new Result<T>(false, default, error, null);
    }

    /// <summary>
    /// 创建失败结果（包含异常）
    /// </summary>
    /// <param name="error">错误消息</param>
    /// <param name="exception">异常对象</param>
    /// <returns>失败结果</returns>
    public static Result<T> Failure(string error, Exception exception)
    {
        return new Result<T>(false, default, error, exception);
    }

    /// <summary>
    /// 隐式转换（从值到成功结果）
    /// </summary>
    public static implicit operator Result<T>(T value)
    {
        return Success(value);
    }
}
