namespace DI_OneService_MultiImpl
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Text.Json.Serialization;
    using DI_OneService_MultiImpl.Services;
    using DI_OneService_MultiImpl.Models;

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register keyed services using built-in keyed registration (scoped lifetime)
            builder.Services.AddKeyedScoped<IPaymentService, UPIService>(PaymentType.UPI);
            builder.Services.AddKeyedScoped<IPaymentService, CreditCardService>(PaymentType.CreditCard);


#pragma warning disable CS8603 // Possible null reference return.

            // explicitly register the factory delegate so DI can inject it
            builder.Services.AddScoped<Func<PaymentType, IPaymentService>>(
                sp => key => sp.GetKeyedService<IPaymentService>(key));

#pragma warning restore CS8603 // Possible null reference return.

            // enable string <-> enum (so "UPI" binds to PaymentType.UPI)
            builder.Services.ConfigureHttpJsonOptions(opts =>
            {
                opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            var app = builder.Build();

            AddPaymentEndpoint(app);

            app.Run();
        }

        /// <summary>
        /// Registers the payment endpoint on the provided <see cref="WebApplication"/>.
        /// </summary>
        /// <param name="app">The application to add the endpoint to.</param>
        /// <remarks>
        /// Maps POST /pay which accepts a <see cref="PaymentRequest"/> in the request body.
        /// A factory delegate <c>Func&lt;PaymentType, IPaymentService&gt;</c> is resolved from DI and used to
        /// obtain the concrete <see cref="IPaymentService"/> implementation for the requested <see cref="PaymentType"/>.
        /// The endpoint returns a consistent JSON shape: { Message = &lt;result string&gt; }.
        /// </remarks>
        /// <example>
        /// POST /pay
        /// Request body example: { "amount": 100, "paymentType": "UPI" }
        /// Response example: 200 OK -> { "Message": "Payment processed successfully" }
        /// </example>
        /// <example>
        /// Curl command to test the endpoint:
        /// curl -X POST "http://localhost:5290/pay" -H "Content-Type: application/json" -d "{\"amount\":100,\"paymentType\":\"UPI\"}"
        /// </example>
        private static void AddPaymentEndpoint(WebApplication app)
        {
            /*
             How the delegate is provided:
                When the minimal-API handler is activated for the request, the DI system constructs the handler parameters 
                and injects a delegate instance Func<PaymentType, IPaymentService>.
             */
            app.MapPost("/pay", (PaymentRequest req, Func<PaymentType, IPaymentService> factory) =>
            {

                if (string.IsNullOrWhiteSpace(req.PaymentType)
                    || !Enum.TryParse<PaymentType>(req.PaymentType, ignoreCase: true, out var paymentType)
                    || !Enum.IsDefined(paymentType))
                {
                    return Results.BadRequest(new { Message = $"Unsupported payment type: {req.PaymentType}" });
                }

                //Invokde the factory delegate to resolve PaymentService based on the PaymentType.
                var svc = factory(paymentType);
        
                // Process the payment and get a human-readable result string.
                var result = svc.ProcessPayment(req.Amount);

                // Return a simple, consistent response shape.
                // HTTP 200 OK with JSON: { "Message": "<result>" }
                return Results.Ok(new { Message = result });
            }) ;
        }
    }

}


