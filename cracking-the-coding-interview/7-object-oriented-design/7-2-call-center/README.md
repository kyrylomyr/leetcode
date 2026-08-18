# 7.2 Call Center

## Solution

`Employee` class describes the person and their job title. There are no concrete lists of employees of different ranks. Instead of having them fixed, the more flexible way would be to keep a tree structure of employee relations: whom the employee manages, and who manages them. This way we can describe quite complex departments for the case, when, for example, a call must be not escalated, but simply redirected to responders of another department (this logic is not covered in the code). An employee is not responsible to do the actual escalation of the call. They should only do their job and report the status of it.

`Call` class provides information about the phone number and when the call happened (maybe to handle some priority in the future) and also tracks employees who have tried to respond and the status of their attempt. This way every next attempt to handle the call can take into account what the call center should do.

`CallCenter` class is responsible for dispatching calls, keeping a queue of them, and doing the correct call redirection depending on handling results. `DispatchCall()` doesn't implement any loops over calls. Instead, it contains a logic of a single attempt to dispatch a call considering previous attempts. Some external queue manager is needed to dispatch existing calls again and again when some employees become free.
