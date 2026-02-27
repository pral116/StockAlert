
Most stock apps feel like a black box. I built StockAlerts to get under the hood of real-time data processing. 
It’s a distributed system that monitors live market data and triggers user-defined alerts the second a price target is hit.

Instead of one giant application, I split this into specialized services that "talk" to each other via a message broker.
This makes the system resilient—even if the API goes down for maintenance, the Price Worker keeps gathering data.

-----------The Architecture------------------
Price Provider (.NET Worker Service): My "Market Scanner." It polls the Finnhub API for live quotes and broadcasts updates.

Alert API (ASP.NET Core): The brain of the operation. It manages user alerts in a database and listens for price updates to see if any targets have been met.

RabbitMQ + MassTransit: The nervous system. It handles all the messaging between services so they stay decoupled.

Docker & Kubernetes: The infrastructure that ensures "it works on my machine" also means "it works in the cloud."

------Tech Stack------------
Language: C# 12 / .NET 8
Messaging: RabbitMQ with MassTransit
Database: Entity Framework Core (SQL Server/PostgreSQL)
Containerization: Docker & Docker Compose
Orchestration: Kubernetes (K8s) manifests included
Data Source: Finnhub REST API