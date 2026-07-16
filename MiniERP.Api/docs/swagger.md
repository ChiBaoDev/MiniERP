
# Challenge 02 - Customer & Supplier API Documentation

## Customer API

| Method | Endpoint            | Description           |
| ------ | ------------------- | --------------------- |
| POST   | /api/customers      | Create a new customer |
| GET    | /api/customers      | Get all customers     |
| GET    | /api/customers/{id} | Get customer by ID    |
| PUT    | /api/customers/{id} | Update customer       |
| DELETE | /api/customers/{id} | Delete customer       |

## Supplier API

| Method | Endpoint            | Description           |
| ------ | ------------------- | --------------------- |
| POST   | /api/suppliers      | Create a new supplier |
| GET    | /api/suppliers      | Get all suppliers     |
| GET    | /api/suppliers/{id} | Get supplier by ID    |
| PUT    | /api/suppliers/{id} | Update supplier       |
| DELETE | /api/suppliers/{id} | Delete supplier       |

## Validation Rules

* Customer name is required.
* Supplier name is required.
* Email must be a valid format if provided.
* Phone number must be unique within customers or suppliers.
* Customer cannot be deleted if related sales orders exist.
* Supplier cannot be deleted if related purchase orders exist.
