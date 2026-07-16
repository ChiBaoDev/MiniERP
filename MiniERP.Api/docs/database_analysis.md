
# Database Analysis

## Overview

Database for inventory management system.

## Entities

### Users

Store system users.

### Roles

Manage authorization roles.

### Products

Store product information.

### Inventory

Track product stock quantity.

## Relationships

- Users have many Roles through user_roles
- Products belong to Categories
- Purchase Orders contain Purchase Order Items
- Sales Orders contain Sales Order Items

## Design Decisions

- Use UUID as primary key
- Use foreign keys for data integrity
- Separate order and order_items tables
