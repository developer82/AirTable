# AirTable — Features

This document describes the features of the AirTable application in detail.

## Platform / Infrastructure

### Health Check
- **Endpoint:** `GET /health`
- **Auth:** Anonymous.
- **Response:** `200 OK` with `{ "status": "Healthy", "timestamp": "<UTC>" }`.
- **Purpose:** Liveness/readiness probe and confirmation that the FastEndpoints pipeline is wired correctly.

### API Documentation
- **Swagger UI** is served (FastEndpoints.Swagger) for interactive API exploration, including a JWT bearer authorize button.

### Persistence (SQLite)
- Data is persisted in a **SQLite** database via Dapper (`ConnectionStrings:Sqlite`, default `Data Source=airtable.db`).
- On startup the schema is created if missing (`Users`, `Cells`) and a sample user is seeded.
- `Cells` is keyed by cell address; cell writes are upserted so values survive restarts.

### In-Memory Caching
- The full sheet is held in memory (`IMemoryCache`) as a single `Sheet` aggregate, loaded through from the database on first access.
- Reads (`GET /cells/{address}`, `GET /sheet`) are served entirely from the cached sheet; writes mutate the cached sheet and persist the changed cell.

---

## Authentication

### Login
- **Endpoint:** `POST /login`
- **Auth:** Anonymous.
- **Request:** `{ "username": "...", "password": "..." }` (both required; `400` otherwise).
- **Response:** `200 OK` with `{ "token": "<JWT>" }` on success; `401 Unauthorized` for invalid credentials.
- **Behavior:** Credentials are validated against persisted users and a signed JWT bearer token is issued (`Auth:JwtSigningKey`, lifetime `Auth:ExpiryMinutes`).
- **Sample user:** `Name: Ophir`, `Username: Ophir`, `Password: 123456`.
- **Note:** Passwords are stored and compared as plain text per project requirements — not production-grade.

> All cell and sheet endpoints below require an `Authorization: Bearer <token>` header. Missing/invalid tokens return `401 Unauthorized`.

## Spreadsheet

### Cell types
A cell's value is classified automatically from its raw text:
- **Value** — a number, e.g. `5`, `5.7`, `-2`, `400`.
- **Ref** — a single reference to another cell, e.g. `B3`, `F9`.
- **Formula** — a plus-only expression mixing numbers and/or references, e.g. `A3+B6+88`.

Addresses are column letters followed by a row number (e.g. `A1`, `AA100`), case-insensitive and normalized to upper case. Rows and columns are unbounded.

### Set a cell
- **Endpoint:** `POST /cells/{address}`
- **Request:** `{ "value": "<number | ref | formula>" }`.
- **Response:** `204 No Content` on success.
- **Errors:** `400 Bad Request` for a malformed address or an unclassifiable value.

### Get a cell (computed value)
- **Endpoint:** `GET /cells/{address}`
- **Response:** `200 OK` with `{ "address": "A1", "value": <number> }`.
- **Evaluation:** References and formulas are resolved recursively (a referenced cell may itself be a ref or formula). Numbers in formulas are added directly.
- **Empty / unset cells** evaluate to `0`.
- **Errors:** `400 Bad Request` for a malformed address; `409 Conflict` when the cell participates in a **circular reference**.

### Full sheet state (bonus)
- **Endpoint:** `GET /sheet`
- **Response:** `200 OK` with `{ "cells": [ { "address", "rawValue", "type", "value", "error" }, ... ] }`.
- Each set cell reports its raw value, type, and computed value. Cells that cannot be evaluated (e.g. circular references) report a null `value` and an `error` message.

### Circular-reference protection
- Formula/ref evaluation tracks the current evaluation path in a `HashSet`. Revisiting a cell already on the path raises a circular-reference error, preventing infinite loops. Cells legitimately reached via multiple distinct paths (e.g. `C1 = A1 + B1` where `B1 = A1`) are evaluated correctly.

---

_Add new features below as they are implemented._
