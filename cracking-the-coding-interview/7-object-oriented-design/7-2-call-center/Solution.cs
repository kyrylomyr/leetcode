using System.Collections.Concurrent;

public class Employee
{
    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }

    public string Name { get; }

    public string JobTitle { get; set; } = "New Employee";

    public IList<Employee> ManagedBy { get; } = new List<Employee>();

    public IList<Employee> Manages { get; } = new List<Employee>();

    public Task<CallHandleResult> HandleCall(Call call)
    {
        call.Answer();

        // Return CallHandleResult(true) when call was handled successfully.
        // Return CallHandleResult(false, "Escalate/redirect to another respondent/etc.") when the current
        // respondent can't handle the call and it should be redirected to the more experienced employee,
        // employee from the another department, or manager.
        return Task.FromResult(new CallHandleResult(true));
    }
}

public class Call
{
    public Call(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
        Happened = DateTime.Now;
    }

    public string PhoneNumber { get; }

    public DateTime Happened { get; }

    public IList<Employee> HandledBy { get; } = new List<Employee>();

    public CallHandleResult? Status { get; set; }

    public void PlayWaitingMusic()
    {
        // ...
    }

    public void Answer()
    {
        // ...
    }
}

// String details can be implemented with something smarter (e.g. enum or more detailed instructions).
public record CallHandleResult(bool IsResolved, string? Details = null);

public class EmployeeRegistry
{
    public IList<Employee> Employees { get; } = new List<Employee>();

    public IEnumerable<Employee> Respondents => Employees.Where(emp => emp.Manages.Count == 0);
}

public class CallCenter
{
    private readonly ConcurrentDictionary<Call, Employee?> calls = new();
    private readonly EmployeeRegistry registry;

    public CallCenter(EmployeeRegistry registry)
    {
        this.registry = registry;
    }

    public async Task DispatchCall(Call call)
    {
        if (calls.TryGetValue(call, out var handler) && handler == null)
        {
            // Dispatched again because previously everyone was busy.
            if (call.Status == null)
            {
                // Call was added to the queue and has never been handled yet.
                await HandleCall(call, registry.Respondents);
            }
            else if (call.Status?.Details == "escalate")
            {
                var managersOfLastHandler = call.HandledBy.Last().ManagedBy;
                await HandleCall(call, managersOfLastHandler);
            }
            else if (call.Status?.Details == "???")
            {
                // Other logic for redirecting to another call handler.
            }
        }
        else if (handler != null)
        {
            // Just ignore dispatch in this case.
            return;
        }
        else
        {
            // Call is dispatched for the first time.
            await HandleCall(call, registry.Respondents);
        }
    }

    private async Task HandleCall(Call call, IEnumerable<Employee> employees)
    {
        // Find a free handler.
        var handler = employees.FirstOrDefault(emp => !calls.Values.Contains(emp));
        if (handler != null)
        {
            calls[call] = handler;
            call.Status = await handler.HandleCall(call);
            if (call.Status.IsResolved)
            {
                // Call was resolved and can be removed from the queue.
                calls.TryRemove(call, out var _);
                return;
            }
            else
            {
                // Call wasn't resolved. Attempt must be saved.
                call.HandledBy.Add(handler);
                calls[call] = null;
            }
        }

        // A new attempt of dispatch is needed.
        call.PlayWaitingMusic();
        return;
    }
}