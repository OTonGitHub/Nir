namespace First;

public class LambdaDemo
{
  private System.Timers.Timer? _timer;

  public void InitTimer()
  {
    _timer = new System.Timers.Timer(5000);
    _timer.Elapsed += (sender, args) => Console.WriteLine("Hello Notebook");
    _timer.Enabled = true;
  }
}