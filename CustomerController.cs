using MDIndiaTask.Models;
using MDIndiaTask.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MDIndiaTask.Controllers
{
    public class CustomerController : Controller
    {
        private readonly MdindiaDbContext _context;

        public CustomerController(MdindiaDbContext context)
        {
            _context = context;
        }

        // Display form or load an existing customer
        [HttpGet]
        public async Task<IActionResult> Index(int? id)
        {
            var model = new CustomerFormViewModel();

            if (id.HasValue)
            {
                var customer = await _context.Customers
                    .Include(c => c.CustomerAddresses)
                    .FirstOrDefaultAsync(c => c.CustomerId == id.Value);

                if (customer == null)
                {
                    TempData["Error"] = "Customer not found.";
                    return View(model);
                }

                model.CustomerId = customer.CustomerId;
                model.FirstName = customer.FirstName;
                model.LastName = customer.LastName;
                model.DateOfBirth = customer.DateOfBirth;
                model.Gender = customer.Gender;

                model.Addresses = customer.CustomerAddresses
                    .Select(a => new CustomerAddressFormViewModel
                    {
                        AddressId = a.AddressId,
                        Address = a.Address,
                        Pincode = a.Pincode,
                        City = a.City,
                        State = a.State,
                        Country = a.Country
                    }).ToList();
            }

            if (model.Addresses.Count == 0)
            {
                model.Addresses.Add(new CustomerAddressFormViewModel());
            }

            return View(model);
        }

        // Save a new customer or update an existing customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CustomerFormViewModel model)
        {
            // Remove completely empty address rows
            model.Addresses = model.Addresses
                .Where(a =>
                    !string.IsNullOrWhiteSpace(a.Address) ||
                    !string.IsNullOrWhiteSpace(a.Pincode) ||
                    !string.IsNullOrWhiteSpace(a.City) ||
                    !string.IsNullOrWhiteSpace(a.State) ||
                    !string.IsNullOrWhiteSpace(a.Country))
                .ToList();

            // Require at least one address
            if (model.Addresses.Count == 0)
            {
                ModelState.AddModelError(
                    "Addresses",
                    "Please enter at least one address.");
            }

            if (!ModelState.IsValid)
            {
                if (model.Addresses.Count == 0)
                {
                    model.Addresses.Add(
                        new CustomerAddressFormViewModel());
                }

                return View("Index", model);
            }

            Customer customer;

            if (model.CustomerId.HasValue)
            {
                customer = await _context.Customers
                    .Include(c => c.CustomerAddresses)
                    .FirstOrDefaultAsync(
                        c => c.CustomerId == model.CustomerId.Value);

                if (customer == null)
                {
                    return NotFound("Customer not found.");
                }
            }
            else
            {
                customer = new Customer();
                _context.Customers.Add(customer);
            }

            customer.FirstName = model.FirstName;
            customer.LastName = model.LastName;
            customer.DateOfBirth = model.DateOfBirth;
            customer.Gender = model.Gender;

            // Save first to generate CustomerID for a new customer
            await _context.SaveChangesAsync();

            var existingAddresses = customer.CustomerAddresses.ToList();

            // Update existing addresses, add new ones, remove deleted ones
            foreach (var addressModel in model.Addresses)
            {
                if (addressModel.AddressId.HasValue)
                {
                    var existingAddress = existingAddresses
                        .FirstOrDefault(a =>
                            a.AddressId == addressModel.AddressId.Value);

                    if (existingAddress == null)
                    {
                        ModelState.AddModelError(
                            "Addresses",
                            "An address does not belong to this customer.");

                        return View("Index", model);
                    }

                    existingAddress.Address = addressModel.Address;
                    existingAddress.Pincode = addressModel.Pincode;
                    existingAddress.City = addressModel.City;
                    existingAddress.State = addressModel.State;
                    existingAddress.Country = addressModel.Country;
                }
                else
                {
                    customer.CustomerAddresses.Add(new CustomerAddress
                    {
                        Address = addressModel.Address,
                        Pincode = addressModel.Pincode,
                        City = addressModel.City,
                        State = addressModel.State,
                        Country = addressModel.Country
                    });
                }
            }

            var submittedAddressIds = model.Addresses
                .Where(a => a.AddressId.HasValue)
                .Select(a => a.AddressId!.Value)
                .ToHashSet();

            foreach (var address in existingAddresses)
            {
                if (!submittedAddressIds.Contains(address.AddressId))
                {
                    _context.CustomerAddresses.Remove(address);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Customer saved successfully!";

            return RedirectToAction(
                "Index", new { id = customer.CustomerId });
        }
    }
}