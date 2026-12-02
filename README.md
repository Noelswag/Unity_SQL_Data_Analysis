# Unity Client-Server Telemetry & SQL Analytics System

A collaborative client-server telemetry and analytics tool built during my BSc in Video Game Design & Development at **Universitat Politècnica de Catalunya (UPC)**. The system captures gameplay events from a Unity client, stores them in a relational MySQL database via PHP endpoints, and visualizes the queried metrics directly inside the Unity Editor.

## Tech Stack
* **Client & Editor Tool:** C#, Unity (`UnityWebRequest`, `HttpWebRequest`)
* **Backend API:** PHP (`POST` / `GET` endpoints returning JSON)
* **Database:** MySQL (Relational schema with `JOIN`s, aggregations, and session/user filtering)

## Architecture & Key Features
* **Session Lifecycle Management (`SessionManager.cs`):** Initializes user sessions via non-blocking `UnityWebRequest` coroutines, maintains active sessions with periodic heartbeats, and uses a synchronous `HttpWebRequest` (TLS 1.2) fallback on application pause or quit to prevent dropped timestamps.
* **Event Ingestion (`POST` Endpoints):** Records 3D coordinates (`x, y, z`), timestamps, and session IDs for player positions, deaths, enemy kills, item pickups, and victories across relational tables (`users`, `sessions`, `positions`, `death_table`, `enemy_deaths`, `pickup_table`, `victory_table`).
* **Analytics API & Editor Visualization (`GET` Endpoints):** Queries stored telemetry using multi-table `JOIN`s, `ORDER BY`, and `MAX` aggregations filtered by `user_id` or `session_id`, serving structured JSON payloads to a custom Unity Editor visualization tool.

## Notes
* **Server Status:** The backend and MySQL database were originally hosted on a UPC student server that was decommissioned after the course concluded. To run locally, import the schema into a local MySQL instance (e.g., XAMPP/WAMP) and update the database credentials and endpoint URLs.
* **Credits:** Developed collaboratively as part of a university team project at UPC alongside https://github.com/Drauguer