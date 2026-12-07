using TaskManager.Application.Ports;
using TaskManager.Domain;

namespace TaskManager.Cli;

/// <summary>
/// A second INBOUND adapter over the SAME ports — proof that the UI is
/// replaceable. The CLI talks to ITaskManager exactly like the HTTP API does.
/// If a use case needs to change, it changes once, in the application layer.
/// </summary>
public static class TaskCli
{
    public static int Run(string[] args, ITaskManager tasks)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("usage:");
            Console.WriteLine("  add <title> [<description>]");
            Console.WriteLine("  start <id>");
            Console.WriteLine("  complete <id>");
            Console.WriteLine("  assign <id> <person>");
            Console.WriteLine("  list");
            return 1;
        }

        try
        {
            switch (args[0].ToLowerInvariant())
            {
                case "add":
                {
                    if (args.Length < 2) return usage("add needs a title");
                    var task = tasks.CreateTask(args[1], args.Length > 2 ? args[2] : string.Empty);
                    Console.WriteLine($"created {task.Id.Value} — {task.Title}");
                    return 0;
                }
                case "start":
                    return mutate(tasks, args, t => t.Start(), "started");
                case "complete":
                    return mutate(tasks, args, t => t.Complete(), "completed");
                case "assign":
                {
                    if (args.Length < 3) return usage("assign needs an id and a person");
                    return mutate(tasks, args, t => t.Assign(args[2]), $"assigned to {args[2]}");
                }
                case "list":
                {
                    foreach (var t in tasks.ListTasks())
                        Console.WriteLine($"{t.Id.Value}  [{t.Status,-10}]  {t.Title}  ({t.AssignedTo ?? "unassigned"})");
                    return 0;
                }
                default:
                    return usage($"unknown command '{args[0]}'");
            }
        }
        catch (FormatException)
        {
            Console.Error.WriteLine($"'{string.Join(" ", args.Skip(1))}' is not a task id (expected a Guid).");
            return 1;
        }
        catch (DomainRuleException ex)
        {
            Console.Error.WriteLine($"rule: {ex.Message}");
            return 2;
        }
        catch (TaskNotFoundException ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 3;
        }
    }

    private static int mutate(ITaskManager tasks, string[] args, Action<TaskItem> rule, string verb)
    {
        if (args.Length < 2) return usage($"{verb} needs an id");
        var task = tasks.GetTask(TaskId.From(args[1]));
        rule(task);
        // GetTask returns the same instance the service mutates, so the
        // rule has already been applied; re-read to be explicit about it:
        var updated = tasks.GetTask(task.Id);
        Console.WriteLine($"{updated.Status}: {updated.Title}");
        return 0;
    }

    private static int usage(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }
}
