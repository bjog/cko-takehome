# README

Note that the controller tests need to have the bank simulator running. Start it with `docker-compose up` before running `dotnet test`.

## Assumptions

- Rejected payments are not stored
- If the bank API returns an error response the gateway returns `503 Service Unavailable`.
- The payment amount must be greater than 0.
- A card expiring in the current month is treated as expired.

## Design considerations

- The request flow is controller → service → validator → acquiring bank → repository.
- The validator turns the merchant's `PostPaymentRequest` into a `PaymentRequest` domain type, so we have a validated type we can work with.
- The bank's request and response formats (`BankPaymentRequest`, `BankPaymentResponse`) are kept inside `AcquiringBank`. The rest of the gateway only sees domain types, so a change to the bank's API stays in one place.
- Only the last four digits of the card number are stored, and the CVV is never stored in the repository.
- Unit tests cover the validator, service, bank client and repository. 
- The controller tests run end to end against the bank simulator.
