# Modelo de datos

```mermaid
erDiagram
    User ||--o{ Board : "He owns"
    Board ||--o{ BoardColumn : It has
    BoardColumn ||--o{ Card : contains
```
