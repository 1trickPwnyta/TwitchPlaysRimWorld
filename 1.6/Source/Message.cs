using System.Collections.Specialized;

namespace TwitchPlaysRimWorld
{
    public struct Message
    {
        public string recipient;
        public string message;

        public Message(string recipient, string message)
        {
            this.recipient = recipient;
            this.message = message;
        }

        public NameValueCollection ToNameValueCollection()
        {
            NameValueCollection values = new NameValueCollection
            {
                { "recipient", recipient },
                { "message", message }
            };
            return values;
        }
    }
}
