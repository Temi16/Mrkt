using System.Text.Json.Serialization;

namespace Mrkt.Contracts.Models;

public record BaseResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("errors")]
    public List<ErrorResponse>? Errors { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    protected BaseResponse(bool success, string? message = null, List<ErrorResponse>? errors = null)
    {
        Success = success;
        Message = message;
        Errors = errors;
    }

    public static BaseResponse CreateSuccess(string? message = null) => new(true, message);
    public static BaseResponse<T> CreateSuccess<T>(T data, string? message = null) => BaseResponse<T>.CreateSuccess(data, message);
    public static BaseResponse CreateFailure(string message, List<ErrorResponse>? errors = null) => new(false, message, errors);
}

public record BaseResponse<T> : BaseResponse
{
    [JsonPropertyName("data")]
    public T? Data { get; init; }

    protected BaseResponse(bool success, T? data = default, string? message = null, List<ErrorResponse>? errors = null)
        : base(success, message, errors)
    {
        Data = data;
    }

    public static BaseResponse<T> CreateSuccess(T data, string? message = null) => new(true, data, message);
    public static new BaseResponse<T> CreateFailure(string message, List<ErrorResponse>? errors = null) => new(false, default, message, errors);
}

public record ErrorResponse(string Message, string? Code = null, bool IsValidation = false);
