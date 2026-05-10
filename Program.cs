using System.Text.Json;

string json = File.ReadAllText("workouts.json");

var workouts = JsonSerializer.Deserialize<List<Workout>>(json);

foreach (var w in workouts)
{
    Console.WriteLine($"{w.Name} - {w.Duration} minutes");
}

class Workout
{
    public string Name { get; set; }
    public int Duration { get; set; }
}
