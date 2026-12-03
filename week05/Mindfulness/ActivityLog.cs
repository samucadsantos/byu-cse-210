using System;
using System.Collections.Generic;
using System.IO;

public class ActivityLog
{
    private string _fileName;
    private Dictionary<string, int> _timesPerformed = new Dictionary<string, int>();
    private Dictionary<string, int> _secondsPerformed = new Dictionary<string, int>();

    public ActivityLog(string fileName)
    {
        _fileName = fileName;
    }

    public void Record(Activity activity)
    {
        string name = activity.GetName();
        _timesPerformed[name] = _timesPerformed.GetValueOrDefault(name) + 1;
        _secondsPerformed[name] = _secondsPerformed.GetValueOrDefault(name) + activity.GetDuration();
    }

    public void Display()
    {
        Console.Clear();
        Console.WriteLine("Activity log:");
        Console.WriteLine();

        if (_timesPerformed.Count == 0)
        {
            Console.WriteLine("No activities recorded yet.");
            return;
        }

        foreach (string name in _timesPerformed.Keys)
        {
            Console.WriteLine($"{name}: {_timesPerformed[name]} time(s), {_secondsPerformed[name]} seconds in total");
        }
    }

    public void Save()
    {
        using (StreamWriter writer = new StreamWriter(_fileName))
        {
            foreach (string name in _timesPerformed.Keys)
            {
                writer.WriteLine($"{name}|{_timesPerformed[name]}|{_secondsPerformed[name]}");
            }
        }
    }

    public void Load()
    {
        if (!File.Exists(_fileName))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(_fileName))
        {
            string[] parts = line.Split('|');

            if (parts.Length == 3 && int.TryParse(parts[1], out int times) && int.TryParse(parts[2], out int seconds))
            {
                _timesPerformed[parts[0]] = times;
                _secondsPerformed[parts[0]] = seconds;
            }
        }
    }
}
