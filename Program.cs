using System;
using HypeMan;
using MongoDB.Driver.Linq;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

class Program
{

    static void Main(string[] args)
    {

        // twilio creds



        //getting quotes from mongodb
        DB db = new();
        List<Contact> contacts = db.GetAllContacts();
        Quote quote = db.GetQuote();
        //var qt = db.GetAllQuotes().AsQueryable().Sample(20);


        if (quote != null && contacts.Count > 0)
        {
            SendMessage(contacts, quote);
        }

    }

    public static void SendMessage(List<Contact> contacts, Quote quote)
    {
        const string accountSid = "REMOVED";
        const string authToken = "REMOVED";
        // Initialize Twilio client
        TwilioClient.Init(accountSid, authToken);

        foreach (Contact contact in contacts)
        {
            //Creatring the message string
            var messageText = $"{contact.name}, your quote of the day:\n{quote.detail}\n-{quote.author}";

            var message = MessageResource.Create(
            body: messageText,
            from: new PhoneNumber("+14434291713"), // Your Twilio number
            to: new PhoneNumber(contact.phoneNumber) // Recipient's number
            );
        }
    }
}
