

public class VideoEncoder
{
    public event NotifyHandler VideoEncoded; // The event

    public void Encode()
    {
        Console.WriteLine("Encoding video...");
        Thread.Sleep(2000); // Simulate work
        VideoEncoded("ActionMovie.mp4"); // Pull the trigger
    }


    var encoder = new VideoEncoder();
    var mail = new MailService();
    var db = new DatabaseService();

    // The Magic: Subscribing to the event
    encoder.VideoEncoded += mail.OnVideoEncoded;
    encoder.VideoEncoded += db.OnVideoEncoded;

    encoder.Encode();






    // virtual "trigger" function
    protected virtual void OnVideoEncoded(string title)
    {
        //Check for null (if no one is subscribed) Rememeber - "?" is Null-conditional Operator!
        VideoEncoded?.Invoke(% "Finished encoding {title}");
    }
}
