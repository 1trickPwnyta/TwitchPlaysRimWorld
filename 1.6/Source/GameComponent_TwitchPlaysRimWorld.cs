using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using TwitchPlaysRimWorld.Commands;
using Verse;

namespace TwitchPlaysRimWorld
{
    [StaticConstructorOnStartup]
    public class GameComponent_TwitchPlaysRimWorld : GameComponent
    {
        private static readonly WebClient client = new WebClient();
        private static readonly Queue<TwitchCommand> commands = new Queue<TwitchCommand>();
        private static readonly Queue<Message> messages = new Queue<Message>();

        public GameComponent_TwitchPlaysRimWorld() { }

        public GameComponent_TwitchPlaysRimWorld(Game _) : this() { }

        public override void GameComponentUpdate()
        {
            if (commands.Any())
            {
                lock (commands)
                {
                    while (commands.TryDequeue(out TwitchCommand command))
                    {
                        command.Execute();
                    }
                }
            }
        }

        public static void QueueMessage(Message message) => messages.Enqueue(message);

        static GameComponent_TwitchPlaysRimWorld()
        {
            new Thread(() =>
            {
                Thread.CurrentThread.IsBackground = true;
                while (true)
                {
                    try
                    {

                        while (messages.TryDequeue(out Message message))
                        {
                            client.UploadValues("http://localhost:62900/message", message.ToNameValueCollection());
                        }

                        string result = client.DownloadString("http://localhost:62900/queue");
                        if (Current.ProgramState == ProgramState.Playing)
                        {
                            TwitchCommand[] queue = JsonConvert.DeserializeObject<TwitchCommand[]>(result);
                            if (queue.Any())
                            {
                                lock (commands)
                                {
                                    foreach (TwitchCommand command in queue)
                                    {
                                        commands.Enqueue(command);
                                    }
                                }
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                    Thread.Sleep(1000);
                }
            }).Start();
        }
    }
}
