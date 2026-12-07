using TaskManager.Application;
using TaskManager.Application.Ports;
using TaskManager.Domain;
using TaskStatus = TaskManager.Domain.TaskStatus;

namespace TaskManager.Tests;

/// <summary>
/// The workshop's favourite test: no mocks, no database, no HTTP host.
/// A test is just ANOTHER ADAPTER over the inbound port — the same contract
/// the API and the CLI use. That is Alistair Cockburn's point about tests
/// and why Ian Cooper keeps repeating it.
/// </summary>
public class TaskManagerServiceTests
{
    private static TaskManagerService CreateService(out ITaskRepository repository)
    {
        repository = new InMemoryTaskRepository();
        return new TaskManagerService(repository);
    }

    [Fact]
    public void CreateTask_enforces_the_title_rule()
    {
        var tasks = CreateService(out _);

        Assert.Throws<DomainRuleException>(() => tasks.CreateTask("   ", "nothing"));
    }

    [Fact]
    public void StartTask_moves_a_todo_task_into_progress()
    {
        var tasks = CreateService(out _);
        var task = tasks.CreateTask("Write the workshop", "2 hours");

        var started = tasks.StartTask(task.Id);

        Assert.Equal(TaskStatus.InProgress, started.Status);
    }

    [Fact]
    public void CompleteTask_refuses_a_task_that_was_never_started()
    {
        var tasks = CreateService(out _);
        var task = tasks.CreateTask("Skip the queue", string.Empty);

        Assert.Throws<DomainRuleException>(() => tasks.CompleteTask(task.Id));
    }

    [Fact]
    public void AssignTask_after_completion_is_a_rule_violation()
    {
        var tasks = CreateService(out _);
        var task = tasks.CreateTask("Done deal", string.Empty);
        tasks.StartTask(task.Id);
        tasks.CompleteTask(task.Id);

        Assert.Throws<DomainRuleException>(() => tasks.AssignTask(task.Id, "someone"));
    }

    [Fact]
    public void GetTask_of_an_unknown_id_raises_task_not_found()
    {
        var tasks = CreateService(out _);

        Assert.Throws<TaskNotFoundException>(() => tasks.GetTask(TaskId.New()));
    }

    [Fact]
    public void ListTasks_can_filter_by_status()
    {
        var tasks = CreateService(out _);
        var todo = tasks.CreateTask("Later", string.Empty);
        var now = tasks.CreateTask("Now", string.Empty);
        tasks.StartTask(now.Id);

        var inProgress = tasks.ListTasks(TaskStatus.InProgress);

        Assert.Single(inProgress);
        Assert.Equal(now.Id, inProgress[0].Id);
        Assert.Contains(todo, tasks.ListTasks());
    }
}
