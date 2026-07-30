
sequenceDiagram
    participant ProjectA as Project A
    participant ProjectB as Project B
    participant NotificationMS as Notification Microservice
    participant Database as Notification DB

<img width="5180" height="2595" alt="mermaid-ai-diagram-2026-07-30-085710" src="https://github.com/user-attachments/assets/ff241d12-d0b5-43df-9fc8-7162b0a7dd74" />

    ProjectA->>NotificationMS: Event occurs (file upload, record update)
    NotificationMS->>Database: Store message record
    Database-->>NotificationMS: Confirm saved
    NotificationMS->>ProjectB: Deliver message (webhook/queue)
    ProjectB-->>NotificationMS: Acknowledge receipt
    ProjectB->>ProjectB: Process message
