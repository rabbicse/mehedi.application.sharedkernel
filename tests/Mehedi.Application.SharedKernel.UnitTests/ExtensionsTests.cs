using Mehedi.Application.SharedKernel.Extensions;
using Mehedi.Application.SharedKernel.Responses;

namespace Mehedi.Application.SharedKernel.UnitTests;

public class ExtensionsTests
{
    [Fact]
    public void GetGenericTypeName_formats_generic_arguments()
    {
        Assert.Equal("Result<Int32>", Result<int>.Success(1).GetGenericTypeName());
        Assert.Equal("String", "x".GetGenericTypeName());
    }

    [Fact]
    public void Json_round_trip()
    {
        var json = new PagedInfo(1, 20, 3, 55).ToJson();

        var back = json!.FromJson<PagedInfo>();

        Assert.NotNull(back);
        Assert.Equal(55, back.TotalRecords);
    }

    [Fact]
    public void GetAllTypesOf_finds_concrete_implementations()
    {
        var types = typeof(Result).Assembly.GetAllTypesOf<IResult>();

        Assert.Contains(typeof(Result), types);
    }
}
