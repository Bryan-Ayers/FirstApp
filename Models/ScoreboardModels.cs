using System.Text.Json.Serialization;

namespace FirstApp.Models;

public class ScoreboardResponse
{
    [JsonPropertyName("events")]
    public List<ScoreboardEvent> Events { get; set; } = [];
}

public class ScoreboardEvent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("shortName")]
    public string ShortName { get; set; } = "";

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("status")]
    public EventStatus Status { get; set; } = new();

    [JsonPropertyName("competitions")]
    public List<Competition> Competitions { get; set; } = [];
}

public class EventStatus
{
    [JsonPropertyName("clock")]
    public double Clock { get; set; }

    [JsonPropertyName("displayClock")]
    public string DisplayClock { get; set; } = "";

    [JsonPropertyName("period")]
    public int Period { get; set; }

    [JsonPropertyName("type")]
    public StatusType Type { get; set; } = new();
}

public class StatusType
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("detail")]
    public string Detail { get; set; } = "";

    [JsonPropertyName("shortDetail")]
    public string ShortDetail { get; set; } = "";

    [JsonPropertyName("completed")]
    public bool Completed { get; set; }

    [JsonPropertyName("state")]
    public string State { get; set; } = "";
}

public class Competition
{
    [JsonPropertyName("competitors")]
    public List<Competitor> Competitors { get; set; } = [];

    [JsonPropertyName("venue")]
    public Venue? Venue { get; set; }

    [JsonPropertyName("broadcasts")]
    public List<Broadcast> Broadcasts { get; set; } = [];
}

public class Competitor
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("homeAway")]
    public string HomeAway { get; set; } = "";

    [JsonPropertyName("winner")]
    public bool Winner { get; set; }

    [JsonPropertyName("score")]
    public string Score { get; set; } = "0";

    [JsonPropertyName("team")]
    public Team Team { get; set; } = new();

    [JsonPropertyName("records")]
    public List<Record> Records { get; set; } = [];
}

public class Team
{
    [JsonPropertyName("location")]
    public string Location { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("abbreviation")]
    public string Abbreviation { get; set; } = "";

    [JsonPropertyName("color")]
    public string Color { get; set; } = "";

    [JsonPropertyName("alternateColor")]
    public string AlternateColor { get; set; } = "";

    [JsonPropertyName("logo")]
    public string Logo { get; set; } = "";
}

public class Record
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = "";
}

public class Venue
{
    [JsonPropertyName("fullName")]
    public string FullName { get; set; } = "";

    [JsonPropertyName("address")]
    public Address? Address { get; set; }
}

public class Address
{
    [JsonPropertyName("city")]
    public string City { get; set; } = "";

    [JsonPropertyName("state")]
    public string State { get; set; } = "";
}

public class Broadcast
{
    [JsonPropertyName("names")]
    public List<string> Names { get; set; } = [];
}
