using Atlas.Api.Models;
using Atlas.Api.Dtos;

namespace Atlas.Api.Services;

public interface ICustomerService
{
  List<Customer> GetCustomers();
  Customer? GetCustomerById(int id);
  List<Customer> SearchCustomers(string name);
  Customer CreateCustomer(CreateCustomerDto request);
  bool UpdateCustomer(int id, UpdateCustomerDto request);
  bool DeleteCustomer(int id);
}