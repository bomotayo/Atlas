using Atlas.Api.Models;
using Atlas.Api.Dtos;

namespace Atlas.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly List<Customer> _customers = new()
    {
        new Customer
        {
            Id = 1,
            Name = "Alice",
            Email = "alice@example.com"
        },
        new Customer
        {
            Id = 2,
            Name = "Bob",
            Email = "bob@example.com"
        }
    };
  public List<Customer> GetCustomers()
  {
    return _customers.ToList();
  }
  public Customer? GetCustomerById(int id)
  {
    return _customers.FirstOrDefault(c => c.Id == id);
  }

  public List<Customer> SearchCustomers(string name)
  {
    return _customers.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
  }
  public Customer CreateCustomer(CreateCustomerDto request)
  {
    var customer = new Customer
    {
      Id = _customers.Count == 0 ? 1 : _customers.Max(c => c.Id) + 1,
      Name = request.Name,
      Email = request.Email
    };

    _customers.Add(customer);

    return customer;
  }

  public bool UpdateCustomer(int id, UpdateCustomerDto request)
  {
    var customer = GetCustomerById(id);

    if (customer is null)
    {
      return false;
    }

    customer.Name = request.Name;
    customer.Email = request.Email;
    return true;
  }

  public bool DeleteCustomer(int id)
  {
    return _customers.RemoveAll(c => c.Id == id) > 0;
  }

}