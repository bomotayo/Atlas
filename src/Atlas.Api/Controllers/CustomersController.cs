using Microsoft.AspNetCore.Mvc;
using Atlas.Api.Models;
using Atlas.Api.Dtos;
using Atlas.Api.Services;

namespace Atlas.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController: ControllerBase
{
  private readonly ICustomerService _customerService;
  public CustomersController(ICustomerService customerService)
  {
    _customerService = customerService;
  }

  [HttpGet]
  public ActionResult<List<Customer>> GetCustomers()
  {
    return Ok(_customerService.GetCustomers());
  }

  [HttpGet("{id:int}")]
  public ActionResult<Customer> GetCustomerById(int id)
  {
     var customer = _customerService.GetCustomerById(id);

    if (customer is null)
    {
      return NotFound();
    }

    return Ok(customer);
  }
  [HttpGet("search")]
  public ActionResult<List<Customer>> SearchCustomer(
    [FromQuery] string name
  )
  {
    var customers = _customerService.SearchCustomers(name);

    return Ok(customers);
  }

  [HttpPost]
  public ActionResult<Customer> CreateCustomer(
    [FromBody] CreateCustomerDto request
  )
  {
    var customer = _customerService.CreateCustomer(request);

    return CreatedAtAction(
      nameof(GetCustomerById),
      new { id = customer.Id},
      customer
    );
  }
  [HttpPut("{id:int}")]
  public IActionResult UpdateCustomer(
    [FromRoute] int id,
    [FromBody] UpdateCustomerDto request
  )
  {
    return _customerService.UpdateCustomer(id, request) ? NoContent() : NotFound();
  }
 [HttpDelete("{id:int}")]
public IActionResult DeleteCustomer(int id)
{
    return _customerService.DeleteCustomer(id) ? NoContent() : NotFound();
}
}

