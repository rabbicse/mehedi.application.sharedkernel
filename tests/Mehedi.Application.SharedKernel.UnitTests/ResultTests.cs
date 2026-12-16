using Mehedi.Application.SharedKernel.Enums;
using Mehedi.Application.SharedKernel.Exceptions;
using Mehedi.Application.SharedKernel.Responses;

namespace Mehedi.Application.SharedKernel.UnitTests;

public class ResultTests
{
    [Fact]
    public void Success_carries_value_and_ok_status()
    {
        var result = Result<int>.Success(42, "done");

        Assert.True(result.IsSuccess);
        Assert.Equal(ResultStatus.Ok, result.Status);
        Assert.Equal(42, result.Value);
        Assert.Equal("done", result.SuccessMessage);
        Assert.Equal(typeof(int), result.ValueType);
        Assert.Equal(42, result.GetValue());
    }

    [Fact]
    public void Implicit_conversions_round_trip_the_value()
    {
        Result<string> result = "hello";
        string value = result;

        Assert.Equal("hello", value);
    }

    [Fact]
    public void Non_generic_failure_converts_to_generic_result_keeping_errors()
    {
        Result<int> result = Result.NotFound("missing");

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal(["missing"], result.Errors);
        Assert.Equal(default, result.Value);
    }

    [Theory]
    [InlineData(ResultStatus.Error)]
    [InlineData(ResultStatus.Conflict)]
    [InlineData(ResultStatus.CriticalError)]
    [InlineData(ResultStatus.Unavailable)]
    public void Failure_factories_set_status_and_errors(ResultStatus status)
    {
        var result = status switch
        {
            ResultStatus.Error => Result<int>.Error("e"),
            ResultStatus.Conflict => Result<int>.Conflict("e"),
            ResultStatus.CriticalError => Result<int>.CriticalError("e"),
            _ => Result<int>.Unavailable("e"),
        };

        Assert.Equal(status, result.Status);
        Assert.Equal(["e"], result.Errors);
    }

    [Fact]
    public void Invalid_keeps_validation_errors()
    {
        var error = new ValidationException("Name", "Name is required", "required", ValidationSeverity.Error);

        var result = Result<int>.Invalid(error);

        Assert.Equal(ResultStatus.Invalid, result.Status);
        Assert.Same(error, Assert.Single(result.ValidationErrors));
    }

    [Fact]
    public void ValidationException_defaults_strings_to_empty()
    {
        var error = new ValidationException();

        Assert.Equal(string.Empty, error.Identifier);
        Assert.Equal(string.Empty, error.ErrorMessage);
        Assert.Equal(string.Empty, error.ErrorCode);
        Assert.Equal(ValidationSeverity.Error, error.Severity);
    }

    [Fact]
    public void ToPagedResult_copies_value_status_and_paging()
    {
        var paging = new PagedInfo(2, 10, 5, 42);

        var paged = Result<int[]>.Success([1, 2, 3], "ok").ToPagedResult(paging);

        Assert.Equal([1, 2, 3], paged.Value);
        Assert.Equal("ok", paged.SuccessMessage);
        Assert.Same(paging, paged.PagedInfo);
        Assert.Equal(42, paged.PagedInfo.SetTotalRecords(43).TotalRecords - 1);
    }

    [Fact]
    public void Void_result_success_has_ok_status()
    {
        Assert.True(Result.Success().IsSuccess);
        Assert.Equal("saved", Result.SuccessWithMessage("saved").SuccessMessage);
    }
}
