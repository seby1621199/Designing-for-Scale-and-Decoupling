using Grpc.Net.Client;
using SchedulerService.Protos;
using System.Threading.Tasks;
using System.Net.Http;

namespace ApiService.Services
{
    public class SchedulerGrpcClient
    {
        private readonly string _schedulerUrl;
        public SchedulerGrpcClient(string schedulerUrl)
        {
            _schedulerUrl = schedulerUrl;
        }

        private GrpcChannel CreateChannel() => GrpcChannel.ForAddress(_schedulerUrl);

        public async Task<AddTaskReply> UpdateTaskRunningAsync(int id, bool isRunning)
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.UpdateTaskRunningAsync(new UpdateTaskRequest { Id = id, IsRunning = isRunning });
            return reply;
        }

        public async Task<bool> AddTaskAsync(int id, bool isRunning)
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.AddTaskAsync(new TaskModelMessage { Id = id, IsRunning = isRunning });
            return reply.Success;
        }

        public async Task<AddTaskReply> AddTaskReplyAsync(int id, bool isRunning)
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.AddTaskAsync(new TaskModelMessage { Id = id, IsRunning = isRunning });
            return reply;
        }

        public async Task<TaskListReply> GetAllTasksAsync()
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.GetAllTasksAsync(new Empty());
            return reply;
        }

        public async Task<TaskListReply> GetRunningTasksV2Async()
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.GetRunningTasksV2Async(new Empty());
            return reply;
        }

        public async Task<AddTaskReply> DeleteTaskAsync(int id)
        {
            using var channel = CreateChannel();
            var client = new TaskManager.TaskManagerClient(channel);
            var reply = await client.DeleteTaskAsync(new UpdateTaskRequest { Id = id });
            return reply;
        }
    }
}
