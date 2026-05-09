using Microsoft.AspNetCore.Mvc;
using FishTank.Models;
using FishTank.Stores;

namespace FishTank.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TanksController : ControllerBase {
    private readonly TankStore _store;
    public TanksController(TankStore store) => _store = store;

    [HttpGet]
    public IActionResult GetAll() => Ok(_store.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id) {
        var tank = _store.GetById(id);
        return tank == null ? NotFound() : Ok(tank);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTankRequest req) {
        var tank = new Tank(Guid.NewGuid(), req.Name, req.Gallons, req.Livestock, new List<WaterTest>());
        _store.Add(tank);
        return CreatedAtAction(nameof(Get), new { id = tank.Id }, tank);
    }

    [HttpGet("{id}/stats")]
    public IActionResult GetStats(Guid id) {
        var tank = _store.GetById(id);
        if (tank == null) return NotFound();
        return Ok(new { tank.Name, AveragePh = tank.Tests.Any() ? tank.Tests.Average(t => t.Ph) : 0 });
    }
}