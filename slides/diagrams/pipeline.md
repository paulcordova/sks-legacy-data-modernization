```mermaid
flowchart TB
  subgraph L["Legacy application"]
    direction LR
    A["VB6 source"] --> B["Commercial translation"]
    B --> C["WinForms / .NET Framework"]
    C --> D["Business rule inside the form<br/>SQL + UI"]
  end

  subgraph P["This pilot"]
    direction LR
    E["Generate data layer<br/>EntitySpaces"] --> F["Map rules<br/>AI agent + skill"]
    F --> G["Extract to .NET 10<br/>entity + use case"]
    G --> H["Prove it<br/>tests + regeneration"]
  end

  L -.->|"the gap"| P
```