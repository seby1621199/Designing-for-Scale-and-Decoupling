using Grpc.Core;
using SchedulerService.Protos;
using System.Threading.Tasks;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace SchedulerService.Services
{
    public class TaskManagerService : TaskManager.TaskManagerBase
    {
        public override async Task<AddTaskReply> DeleteTask(UpdateTaskRequest request, ServerCallContext context)
        {

            /*
            Stiu ca este cod duplicat dar l-am lasat asa pentru ca merge pe versiunea actuala de RabbitMQ si nu am vrut sa fac modificari majore.
            */
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            var tasks = new List<TaskModelMessage>();
            // Consumă complet coada
            while (true)
            {
                var result = await channel.BasicGetAsync("tasks", true); 
                if (result == null)
                    break;
                var json = Encoding.UTF8.GetString(result.Body.ToArray());
                var task = JsonSerializer.Deserialize<TaskModelMessage>(json);
                if (task != null)
                    tasks.Add(task);
            }
            // Șterge taskul cu id-ul cerut
            var deletedTask = tasks.FirstOrDefault(t => t.Id == request.Id);
            if (deletedTask == null)
            {
                return new AddTaskReply
                {
                    Success = false,
                    Message = $"Task cu id {request.Id} nu a fost găsit.",
                    Task = null
                };
            }
            tasks.Remove(deletedTask);
            // Re-publică toate taskurile rămase în coadă
            foreach (var t in tasks)
            {
                var taskJson = JsonSerializer.Serialize(t);
                var body = Encoding.UTF8.GetBytes(taskJson);
                var props = new RabbitMQ.Client.BasicProperties();
                await channel.BasicPublishAsync(
                    exchange: "",
                    routingKey: "tasks",
                    mandatory: false,
                    basicProperties: props,
                    body: body
                );
            }
            var message = $"Task cu id {request.Id} șters.";
            return new AddTaskReply
            {
                Success = true,
                Message = message,
                Task = deletedTask
            };
        }
        public override async Task<AddTaskReply> UpdateTaskRunning(UpdateTaskRequest request, ServerCallContext context)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            var tasks = new List<TaskModelMessage>();
            // Consumă complet coada
            while (true)
            {
                var result = await channel.BasicGetAsync("tasks", true); 
                if (result == null)
                    break;
                var json = Encoding.UTF8.GetString(result.Body.ToArray());
                var task = JsonSerializer.Deserialize<TaskModelMessage>(json);
                if (task != null)
                    tasks.Add(task);
            }
            // Update the task with the given id
            var updatedTask = tasks.FirstOrDefault(t => t.Id == request.Id);
            if (updatedTask == null)
            {
                return new AddTaskReply
                {
                    Success = false,
                    Message = $"Task with id {request.Id} not found.",
                    Task = null
                };
            }
            updatedTask.IsRunning = request.IsRunning;
            // Re-publish all tasks to the queue
            foreach (var t in tasks)
            {
                var taskJson = JsonSerializer.Serialize(t);
                var body = Encoding.UTF8.GetBytes(taskJson);
                var props = new RabbitMQ.Client.BasicProperties();
                await channel.BasicPublishAsync(
                    exchange: "",
                    routingKey: "tasks",
                    mandatory: false,
                    basicProperties: props,
                    body: body
                );
            }
            var message = $"Task with id {request.Id} updated.";
            return new AddTaskReply
            {
                Success = true,
                Message = message,
                Task = updatedTask
            };
        }
    
        public override async Task<TaskListReply> GetRunningTasksV2(Empty request, ServerCallContext context)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            var tasks = new List<TaskModelMessage>();
            while (true)
            {
                var result = await channel.BasicGetAsync("tasks", false);
                if (result == null)
                    break;
                var json = Encoding.UTF8.GetString(result.Body.ToArray());
                var task = JsonSerializer.Deserialize<TaskModelMessage>(json);
                if (task != null && task.IsRunning)
                    tasks.Add(task);
            }
            return new TaskListReply { Tasks = { tasks } };
        }

        public override async Task<AddTaskReply> AddTask(TaskModelMessage request, ServerCallContext context)
        {
            var taskJson = JsonSerializer.Serialize(new TaskModelMessage { Id = request.Id, IsRunning = request.IsRunning });

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            var body = Encoding.UTF8.GetBytes(taskJson);
            var props = new RabbitMQ.Client.BasicProperties();
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "tasks",
                mandatory: false,
                basicProperties: props,
                body: body
            );

            var message = $"Task with id {request.Id} added.";
            return new AddTaskReply
            {
                Success = true,
                Message = message,
                Task = new TaskModelMessage { Id = request.Id, IsRunning = request.IsRunning }
            };
        }

        public override async Task<TaskListReply> GetAllTasks(Empty request, ServerCallContext context)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(
                queue: "tasks",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
            var tasks = new List<TaskModelMessage>();
            while (true)
            {
                var result = await channel.BasicGetAsync("tasks", false);
                if (result == null)
                    break;
                var json = Encoding.UTF8.GetString(result.Body.ToArray());
                var task = JsonSerializer.Deserialize<TaskModelMessage>(json);
                if (task != null)
                    tasks.Add(task);
            }
            return new TaskListReply { Tasks = { tasks } };
        }
    }
}
