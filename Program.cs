using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.UseCases.Tasks;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Presentation.ConsoleApp;
using TaskManager.Presentation.ConsoleApp.Screens;
using TaskManager.Presentation.ConsoleApp.Screens.Shared;
using TaskManager.Presentation.ConsoleApp.Screens.Tasks;

var services = new ServiceCollection();

// repository
services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

// useCases
services.AddTransient<CreateTaskUseCase>();
services.AddTransient<GetIncompleteTasksUseCase>();
services.AddTransient<CompleteTaskUseCase>();
services.AddTransient<UpdateTaskUseCase>();
services.AddTransient<GetAllTasksUseCase>();
services.AddTransient<GetCompletedTasksUseCase>();
services.AddTransient<GetTaskByIDUseCase>();
services.AddTransient<DeleteTaskUseCase>();
services.AddTransient<DeleteCompletedTasksUseCase>();

// navigation
services.AddSingleton<ScreenManager>();

// screens
services.AddTransient<HomeScreen>();
services.AddTransient<CreateTaskScreen>();
services.AddTransient<IncompleteTasksScreen>();
services.AddTransient<CompletedTasksScreen>();
services.AddTransient<AllTasksScreen>();

// app
services.AddTransient<App>();

var provider = services.BuildServiceProvider();

var app = provider.GetRequiredService<App>();
await app.Run();
