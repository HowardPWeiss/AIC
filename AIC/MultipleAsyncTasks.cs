using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Text.Json.Serialization.Metadata;
using Hello.Presentation;

public class MultipleAsyncTasksClass
{
    public static async Task MultipleAsyncTasks()
    {
        Console.WriteLine($"Main thread started. Thread ID: {Thread.CurrentThread.ManagedThreadId}");

        // Create a list to hold the tasks
        List<Task> tasks = new List<Task>();

        // Start multiple asynchronous operations
        for (int i = 0; i < 5; i++)
        {
            int taskId = i; // Capture the loop variable
            //tasks.Add(DoWorkAsync(taskId));
            Task aTask = Task.Run(() => DoWorkAsync(taskId));
            tasks.Add(aTask);
        }

        // Wait for all tasks to complete
        await Task.WhenAll(tasks);

        Console.WriteLine($"All tasks completed. Main thread finished. Thread ID: {Thread.CurrentThread.ManagedThreadId}");
    }

    public static async Task DoWorkAsync(int taskId)
    {
        Console.WriteLine($"Task {taskId} started on Thread ID: {Thread.CurrentThread.ManagedThreadId}");

        // Simulate some asynchronous I/O-bound work (e.g., network request, file operation)
        //await Task.Delay(TimeSpan.FromSeconds(new Random().Next(1, 4))); // Simulate variable work time

        Random random = new Random();
        int randomInt = -1;

        for (int ii = 0; ii < 500; ii++)
        {
            for (int jj = 0; jj < 1000000; jj++)
            {
                randomInt = random.Next();
            }
        }

        Console.WriteLine($"Task {taskId} finished on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
    }
    

}