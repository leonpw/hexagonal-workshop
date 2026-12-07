using TaskManager.Application;
using TaskManager.Application.Ports;
using TaskManager.Cli;
using TaskManager.Infrastructure;

// The composition root for the CLI: same ports, same handlers,
// different adapter. Compare with TaskManager.Api/Program.cs.
var repository = new InMemoryTaskRepository();
var tasks = new TaskManagerService(repository);

return TaskCli.Run(args, tasks);
