namespace FishTank.Models;

public record Tank(Guid Id, string Name, int Gallons, List<string> Livestock, List<WaterTest> Tests);
public record WaterTest(DateTime Date, double Ph, double Nitrate, double Ammonia);
public record CreateTankRequest(string Name, int Gallons, List<string> Livestock);