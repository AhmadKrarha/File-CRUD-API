---
config:
  layout: elk
  theme: mc
---
sequenceDiagram
    participant ProjectA as Project A
    participant ProjectB as Project B
    participant NotificationMS as Notification Microservice
    participant Database as Notification DB

    ProjectA->>NotificationMS: Event occurs (file upload, record update)
    NotificationMS->>Database: Store message record
    Database-->>NotificationMS: Confirm saved
    NotificationMS->>ProjectB: Deliver message (webhook/queue)
    ProjectB-->>NotificationMS: Acknowledge receipt
    ProjectB->>ProjectB: Process message
