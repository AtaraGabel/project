using DalApi;
using DO;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    public int Create(Customer item)
    {
        if (DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new DalAlreadyExistsException("Customer already exists.");

        DataSource.Customers.Add(item);
        return item.Id;
    }

    public Customer? Read(int id)
    {
        return DataSource.Customers.FirstOrDefault(c => c?.Id == id);
    }
    public Customer? Read(Func<Customer, bool> filter)
    {
        return DataSource.Customers.FirstOrDefault(filter);
    }

    public List<Customer> ReadAll(Func<Customer, bool>? filter = null)
    {
        var customers = DataSource.Customers.OfType<Customer>();

        if (filter != null)
            customers = customers.Where(c => filter(c));

        return customers.ToList();
    }

    public void Update(Customer item)
    {
        if (!DataSource.Customers.Any(c => c?.Id == item.Id))
            throw new DalDoesNotExistException("Customer does not exist.");

        DataSource.Customers = DataSource.Customers
            .Select(c => c?.Id == item.Id ? item : c)
            .ToList();
    }

    public void Delete(int id)
    {
        if (!DataSource.Customers.Any(c => c?.Id == id))
            throw new DalDoesNotExistException("Customer does not exist.");

        DataSource.Customers = DataSource.Customers
            .Where(c => c?.Id != id)
            .ToList();
    }
}