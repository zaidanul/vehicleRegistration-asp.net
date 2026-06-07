using Microsoft.AspNetCore.Mvc;
using vehicle.Models;
using vehicle.Repositories.Interfaces;

namespace vehicle.Controllers;

public class VehiclesController : Controller
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehiclesController(IVehicleRepository vehicleRepository)
    {
        _vehicleRepository = vehicleRepository;
    }
    public async Task<IActionResult> Index(string? searchRegNo, string? searchOwner)
    {
        IEnumerable<Vehicle> vehicles;

        if (!string.IsNullOrWhiteSpace(searchRegNo) || !string.IsNullOrWhiteSpace(searchOwner))
        {
            vehicles = await _vehicleRepository.SearchAsync(searchRegNo, searchOwner);
            ViewData["SearchRegNo"] = searchRegNo;
            ViewData["SearchOwner"] = searchOwner;
        }
        else
        {
            vehicles = await _vehicleRepository.GetAllAsync();
        }

        return View(vehicles);
    }
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var vehicle = await _vehicleRepository.GetByRegistrationNumberAsync(id);
        if (vehicle == null) return NotFound();

        return View(vehicle);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle vehicle)
    {
        if (await _vehicleRepository.ExistsAsync(vehicle.RegistrationNumber))
        {
            ModelState.AddModelError("RegistrationNumber",
                "A vehicle with this Registration Number already exists.");
        }

        if (!ModelState.IsValid) return View(vehicle);

        await _vehicleRepository.AddAsync(vehicle);
        TempData["SuccessMessage"] = "Vehicle record created successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        var vehicle = await _vehicleRepository.GetByRegistrationNumberAsync(id);
        if (vehicle == null) return NotFound();

        return View(vehicle);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Vehicle vehicle)
    {
        if (id != vehicle.RegistrationNumber) return NotFound();
        if (!ModelState.IsValid) return View(vehicle);

        try
        {
            await _vehicleRepository.UpdateAsync(vehicle);
            TempData["SuccessMessage"] = "Vehicle record updated successfully!";
        }
        catch (Exception)
        {
            if (!await _vehicleRepository.ExistsAsync(vehicle.RegistrationNumber))
                return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrEmpty(id)) return NotFound();

        await _vehicleRepository.DeleteAsync(id);
        TempData["SuccessMessage"] = "Vehicle record deleted successfully!";
        return RedirectToAction(nameof(Index));
    }
}
