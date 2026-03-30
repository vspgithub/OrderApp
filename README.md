# OrderApp

**OrderApp** is a simple, thread-safe C# project for placing orders based on incoming price ticks.
The system is designed to:
1. Buy an iPhone share when its price drops below a configured (£1000) threshold.
2. Raise Placed or Errored events depending on the success/failure of the order.
3. Ensure only one order is placed or one error is raised, even when multiple threads call the order simultaneously.

**Requirements**
1. The Order class implements IOrder and depends on IOrderService.
2. The class buys when price is below threshold and raises the Placed event. On failure, the class raises the Errored event.
3. Further buys are prevented once one has been placed or if an error occurs.
4. The class is thread-safe, handling multiple concurrent calls.

**Key Features**
1. Thread-safe using lock and volatile for state management.
2. Events Placed and Errored to notify subscribers.
3. Sets the state accurately even in the event of failures.
4. Configurable buy quantity via internal field (default = 1).
5. Double-checked locking for performance optimization.
. Unit tested with NUnit to verify correct behavior under various conditions.

**Test Cases**

Test cases are implemented using the NUnit framework. The test suite covers:
1. Functional behavior
2. Event handling
3. Error handling
4. Thread safety
5. Idempotency   

**Best Practices**

The project is organized into a structured layout, separating concerns across Events, Models, Services, 
and Interfaces for better maintainability and clarity. 
Used dependency injection, interface-based design for testability and flexibility. 
Also followed clean coding practices like encapsulation, immutability, and comprehensive unit testing.

**Notes**

Open solution in Visual Studio (**built on Visual Studio 2022, Target Framework .NET8.0**),
Build solution,
Open Test Explorer and run all tests to verify functionality.

The Order class is designed to be safe for concurrent execution, making it suitable for multi-threaded trading applications.
NUnit is used to validate thread safety, events, and exception handling.

