# Project Plan: SecResearch Agentic Monolith

## 1. High-Level Architecture
We will follow **Clean Architecture** principles within a single solution. This ensures that the "Agentic" logic (the core of your learning) is decoupled from the technical details like PostgreSQL or the SEC API.

*   **Domain Layer:** Pure C# logic. Entities (Company, Filing, Report), Value Objects, and Domain Exceptions.
*   **Application Layer:** Use Cases (Orchestrating the agent), Interfaces (defining what an `IEdgarClient` or `IFileParser` does), and DTOs.
*   **Infrastructure Layer:** Implementations of interfaces.
    *   **EdgarClient:** Handles HTTP/Rate-limiting for SEC. Registered via a custom `IServiceCollection` extension method (`AddEdgarClient`).
    *   `PostgresRepository`: EF Core implementation for data persistence.
    *   `PdfService`: Uses a library to extract text/binary from PDFs.
    *   `RagService`: Implements the RAG pattern (Retrieve, Augment, Generate).
*   **API Layer:** ASP.NET Core Minimal APIs providing the contract for the UI.
*   **Presentation Layer:** Blazor WebAssembly (or Blazor Auto mode) for a rich, interactive dashboard.

## 2. Technology Stack
*   **Runtime:** .NET 10.
*   **UI:** Blazor (C# end-to-end).
*   **Database:** PostgreSQL.
*   **ORM:** Entity Framework Core.
*   **AI Orchestration:** **Semantic Kernel** (Microsoft's library for building agentic workflows).
*   **PDF Processing:** `PdfPig`.
*   **Vector Search:** `pgvector`.

## 3. Data Strategy (PostgreSQL)
To handle the requirement of storing PDF binary data and preparing for the "Analysis Phase," I suggest the following schema:

### Table: `Companies`
*   `Id` (Guid), `Ticker` (string, indexed), `Name` (string).

### Table: `Filings`
*   `Id` (Guid), `CompanyId` (FK), `SecAccessionNumber` (string), `FilingType` (e.g., 10-K, 10-Q), `FiledDate` (DateTime).

### Table: `Reports` (The Binary Storage)
*   `Id` (Guid), `FilingId` (FK).
*   **`RawContent` (`BYTEA`):** This stores the actual binary PDF data.
*   **`ExtractedText` (`TEXT`):** We will store the parsed text here immediately after processing to save compute time during the AI phase.
*   **`Metadata` (`JSONB`):** To store unstructured info about the PDF.
*   **`Embedding` (`vector(1536)`):** Stores the mathematical representation for semantic search.

## 4. The "Agentic" Component
This is where you will learn the most. Instead of a simple "button click = download," we will implement a **Reasoning Loop**.

1.  **The User Goal:** "I want to see the revenue trends for Apple over the last 3 years."
2.  **The Agent (via Semantic Kernel):**
    *   **Step 1 (Plan):** Recognizes it needs 10-K filings for AAPL.
    *   **Step 2 (Execute):** Calls the `EdgarClient` tool to find filing URLs.
    *   **Step 3 (Execute):** Calls the `Downloader` tool to fetch and store PDFs.
    *   **Step 4 (Observe):** Confirms files are stored and informs the user.

## 5. Implementation Roadmap

### Phase 1: The Foundation (The "CRUD" Stage)
- [x] Set up the Solution and Clean Architecture folders.
- [x] Implement PostgreSQL with EF Core and the `Companies`/`Filings`/`Reports` schema.
- [x] Build the `EdgarClient` to fetch metadata.
- [x] Create the Blazor UI to list companies and search for filings.

### Phase 2: The Pipeline (The "Data" Stage)
- [x] Implement the PDF downloader and `BYTEA` storage logic.
- [x] Integrate a PDF parsing library to extract text.
- [x] Set up a background worker to process downloads.

### Phase 3: The Brain (The "Agentic" Stage)
- [x] Integrate **Semantic Kernel**.
- [x] Convert the "Download/Parse" logic into "Tools" (Plugins) that an AI agent can call.
- [x] Build the "Research Agent" that can interpret user natural language prompts.

### Phase 4: The Analyst (The "RAG" Stage)
- [x] Introduce `pgvector` for semantic search.
- [x] Implement Retrieval-Augmented Generation (RAG) so the agent can answer questions *based on the text inside the PDFs*.
