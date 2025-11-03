using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Planday.Schedule.Api.Controllers;
using Planday.Schedule.Commands;
using Planday.Schedule.Models;
using Planday.Schedule.Models.Requests;
using Planday.Schedule.Models.Responses;

namespace Planday.Schedule.Api.Tests;

public class OpenShiftControllerTests
{
    private readonly Mock<ILogger<OpenShiftController>> _loggerMock;
    private readonly Mock<IOpenShiftCommand> _commandMock;
    private readonly OpenShiftController _controller;

    public OpenShiftControllerTests()
    {
        _loggerMock = new Mock<ILogger<OpenShiftController>>();
        _commandMock = new Mock<IOpenShiftCommand>();
        _controller = new OpenShiftController(_loggerMock.Object, _commandMock.Object);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WhenRequestIsValid()
    {
        // Arrange
        var request = new OpenShiftRequest(DateTime.Now, DateTime.Now.AddHours(1));

        var shift = new Shift(1, null, request.StartTime, request.EndTime);
        _commandMock
            .Setup(c => c.CreateOpenShift(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Ok(shift));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedResult>(result);
        var response = Assert.IsType<ShiftResponse>(createdResult.Value);
        Assert.Equal(shift.Id, response.Id);
        Assert.Equal(shift.Start, response.Start);
        Assert.Equal(shift.End, response.End);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenStartTimeIsGreaterThanEndTimeFails()
    {
        // Arrange
        var request = new OpenShiftRequest(DateTime.Now.AddHours(2),
            DateTime.Now);

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var errors = Assert.IsAssignableFrom<IEnumerable<string>>(badRequestResult.Value);
        Assert.Contains(errors, e => e.Contains("Start time must not be greater than end time."));
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenStartAndEndAreOnDifferentDays()
    {
        // Arrange
        var request = new OpenShiftRequest(
            DateTimeOffset.Now.Date.AddHours(22),       
            DateTimeOffset.Now.Date.AddDays(1).AddHours(2) 
        );

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var errors = Assert.IsAssignableFrom<IEnumerable<string>>(badRequestResult.Value);

        Assert.Contains(errors, e => e.Contains("Start and end time must be on the same day."));
    }
}