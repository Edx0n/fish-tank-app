using FishTank.Models;

namespace FishTank.Stores;

public class TankStore {
    private readonly List<Tank> _tanks = new() {
        new Tank(Guid.NewGuid(), "Community Tank", 20, new List<string> { "Neon Tetra", "Corydoras" }, new List<WaterTest> { new(DateTime.Now.AddDays(-1), 7.2, 5.0, 0) }),
        new Tank(Guid.NewGuid(), "Saltwater Reef", 55, new List<string> { "Clownfish" }, new List<WaterTest> { new(DateTime.Now.AddDays(-2), 8.1, 0.0, 0.01) })
    };

    public IEnumerable<Tank> GetAll() => _tanks;
    public Tank? GetById(Guid id) => _tanks.FirstOrDefault(t => t.Id == id);
    public void Add(Tank tank) => _tanks.Add(tank);
    public bool Delete(Guid id) => _tanks.RemoveAll(t => t.Id == id) > 0;
}