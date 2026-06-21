# DI_OneService_MultiImpl

A minimal .NET 10 minimal-API example that demonstrates dependency injection patterns for "one service, multiple implementations" and resolving a specific implementation at runtime using a key.

Core ideas:
- Register multiple implementations for a single service interface and associate each implementation with a key.
- Resolve a specific implementation at request time using a factory delegate `Func<PaymentType, IPaymentService>`.
- Use built-in DI and minimal APIs to keep the example small and focused.

Target framework: .NET 10

## Concepts demonstrated
- One service interface with multiple implementations (`IPaymentService` -> `UPIService`, `CreditCardService`).
- Keyed (named) service registration using built-in keyed registration (see `Program.cs`).
- Resolving implementations on demand using a factory delegate injected by DI: `Func<PaymentType, IPaymentService>`.
- JSON string <-> enum binding via `JsonStringEnumConverter` so `"UPI"` maps to `PaymentType.UPI`.
- Minimal API endpoint that accepts a `PaymentRequest` and routes the call to the appropriate implementation.

## Problem solved
This project demonstrates how to solve a common DI problem: a single service interface with multiple concrete implementations where the correct implementation must be chosen at runtime based on user input. The sample solves:

- Clean registration of multiple implementations with distinct keys.
- Runtime resolution of the correct implementation via an injected factory delegate.
- Small, testable minimal-API surface that isolates web concerns from business logic.

PaymentType parsing and validation has been implemented in `Program.cs`; the inline validation snippet was removed from the README.

## Key features and coding decisions
- Keyed service registration: shows how to register implementations with a key and keep the DI container configuration explicit and minimal.
- Factory delegate: `Func<PaymentType, IPaymentService>` is registered and injected so handlers resolve services by key without leaking DI details.
- Model / service separation: request models (in `Models/`) are plain records and do not contain logic; business logic resides in services under `Services/`.
- Minimal API: uses .NET 10 minimal APIs to keep the example focused and easy to follow.
- JSON enum binding: `JsonStringEnumConverter` is enabled so JSON strings can map to enum values when appropriate.
- Small, single-responsibility classes: each payment implementation is focused on one responsibility (processing a payment).
- Easily extensible: adding a new payment method requires an enum member, a new service class, and a DI registration.

## Project structure (key files)
- `Program.cs` - minimal API setup, keyed registrations, factory delegate registration, and `/pay` endpoint.
- `Models/PaymentRequest.cs` - request record (`decimal Amount, string PaymentType`).
- `Models/IPaymentService.cs` - service interface.
- `Services/UPIService.cs` - UPI implementation.
- `Services/CreditCardService.cs` - Credit Card implementation.

## How to run
- Open the solution `DI_OneService_MultiImpl.slnx` in Visual Studio and press F5.
- Or run from the command line from the project folder:
  - `dotnet run`

## Sample requests
POST /pay
Content-Type: `application/json`

Request:
```
{ "amount": 100, "paymentType": "UPI" }
```

Curl:
```
curl -X POST "http://localhost:5290/pay" -H "Content-Type: application/json" -d "{\"amount\":100,\"paymentType\":\"UPI\"}"
```

Successful response (HTTP 200):
```
{ "Message": "Processed UPI payment of $100.00" }
```

If an unsupported/invalid `paymentType` is provided the endpoint returns HTTP 400:
```
{ "Message": "Unsupported payment type: UnknownType" }
```

## Extending the example
- To add a new payment method:
  1. Add a new enum member to `PaymentType`.
  2. Create a new `IPaymentService` implementation class.
  3. Register it in `Program.cs` using `AddKeyedScoped<IPaymentService, NewService>(PaymentType.NewMethod)`.

## Notes
- This repo focuses on teaching DI concepts, not production payment processing. `ProcessPayment` implementations are simple simulators.
- The example uses a small surface area (minimal API + a single endpoint) for clarity.
