# SecResearch Agentic Monolith

An advanced, agentic AI application for researching SEC Edgar financial reports. Built with .NET 10 and designed as a modern monolith to master Clean Architecture, Agentic AI workflows, and high-performance data processing.

## 🏗️ Architecture

This project follows **Clean Architecture** principles to ensure the core agentic logic is decoupled from technical implementation details.

### Layered Structure
- **Domain:** Pure C# logic, entities, and domain-driven rules.
- **Application:** Orchestrates use cases, commands, and queries via MediatR.
- **Infrastructure:** Technical implementations (PostgreSQL, SEC API, PDF Parsing, RAG).
- **API:** ASP.NET Core Minimal APIs.
- **Presentation:** Blazor dashboard.

### Data Design Rationale
To optimize performance and prepare for the "Analysis Phase," we maintain a strict separation between **Filings** and **Reports**:

| Entity | Purpose | Data Type | Optimization |
| :--- | :--- | :--- | :--- |
| **`Filing`** | Metadata (Type, Date, Accession #) | Lightweight Strings/Dates | Fast searching and listing. |
| **`Report`** | Content (PDF Binary, Extracted Text, Embeddings) | Heavyweight Blobs (`BYTEA`/`TEXT`/`vector`) | Isolated from metadata queries to prevent "Table Bloat" and slow scans. |

This separation allows us to query thousands of filing records instantly, only fetching the heavy binary/text/vector data when the Agent or User explicitly requests the content.

## 🧠 How the AI "Reads" and "Remembers": The Agentic Brain

To enable the Research Agent to answer complex questions about SEC filings, we use three core technologies that work together to mimic human-like reading and retrieval.

### 1. Embeddings: Turning Text into "Meaning Maps"
Imagine you have a giant map of every concept in the world. On this map, "Apple" and "iPhone" are very close to each other, while "Apple" and "Quantum Physics" are extremely far apart.

**Embeddings** are the mathematical way we create this map. We use an AI model to convert a piece of text (like a paragraph from a 10-K report) into a long list of numbers called a **Vector**. This vector represents the *semantic meaning* of the text. If two pieces of text have similar meanings, their vectors will be mathematically "close" to each other in high-dimensional space.

### 2. pgvector: The AI's Concept-Based Library
Traditional databases search for exact words (e.g., "Find all rows containing 'revenue'"). But what if you ask about "earnings"? A traditional search might miss it.

**pgvector** is a specialized extension for PostgreSQL that allows us to store these "meaning maps" (vectors) and search through them. Instead of looking for matching characters, it performs **Vector Similarity Search**. It asks the database: *"Find me the top 5 paragraphs whose meaning is most similar to the vector for the question 'How much did the company earn?'"*

### 3. RAG (Retrieval-Augmented Generation): The "Open-Book" Exam
Even the smartest AI can hallucinate or forget specific details from a 200-page PDF. **RAG** solves this by giving the AI an "open-book exam."

The RAG process follows three steps:
1.  **Retrieve:** When you ask a question, the system converts your question into a vector and uses `pgvector` to find the most relevant snippets of text from the SEC reports.
2.  **Augment:** The system takes those snippets and "pastes" them into the prompt given to the AI. It essentially says: *"Here is the relevant information from the filings: [Snippet 1], [Snippet 2]. Now, use ONLY this information to answer the user's question."*
3.  **Generate:** The AI reads the provided context and generates a highly accurate, grounded answer.

This prevents the AI from making things up and allows it to "read" thousands of pages of financial data in seconds.



- [x] **Phase 1: The Foundation** (CRUD, Infrastructure, EF Core)
- [x] **Phase 2: The Pipeline** (Background processing, PDF extraction)
- [x] **Phase 3: The Brain** (Semantic Kernel, Agentic Reasoning)
- [x] **Phase 4: The Analyst** (RAG, Vector Search with `pgvector`)

---

## 📚 Resources
- [Implementation Plan](./plan.md)
- [Claude Code Mastery Guide](./claude_code_guide.md)
