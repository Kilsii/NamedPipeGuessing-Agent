using System;
using System.IO;
using System.IO.Pipes;
using System.Text;

namespace AgentApp
{
    class Agent
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Error: Missing parameters. Usage: Agent.exe <Name> <TargetNumber>");
                return;
            }

            string agentName = args[0];
            if (!int.TryParse(args[1], out int targetNumber))
            {
                Console.WriteLine("Error: Invalid target number.");
                return;
            }

            Console.WriteLine($"[Agent {agentName}] Started. Searching for target: {targetNumber}...");

            Random rand = new Random();
            long attempts = 0;
            int guess = -1;

            // Guessing Loop
            while (guess != targetNumber)
            {
                guess = rand.Next(1, 1001);
                attempts++;
            }

            Console.WriteLine($"[Agent {agentName}] Found it in {attempts} attempts! Connecting to Master...");

            // Send result back via Named Pipe
            try
            {
                using (NamedPipeClientStream client = new NamedPipeClientStream(".", "NumberGuessingPipe", PipeDirection.Out))
                {
                    client.Connect(5000); // 5-second timeout connection constraint

                    using (StreamWriter writer = new StreamWriter(client, Encoding.UTF8))
                    {
                        writer.AutoFlush = true;
                        writer.WriteLine($"Agent {agentName} guessed the number {targetNumber}.");
                    }
                }
                Console.WriteLine($"[Agent {agentName}] Success message sent. Exiting.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Agent {agentName}] Failed to send message: {ex.Message}");
            }
        }
    }
}