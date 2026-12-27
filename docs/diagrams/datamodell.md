\# Datamodell INVITAE



```mermaid

erDiagram

&#x20;   ApplicationUser ||--o{ UserCompetence : "har"

&#x20;   Competence ||--o{ UserCompetence : "finns hos"

&#x20;   ApplicationUser ||--o{ Education : "har gått"

&#x20;   ApplicationUser ||--o{ Experience : "har erfarenhet"

&#x20;   ApplicationUser ||--o{ Project : "skapar"

&#x20;   ApplicationUser ||--o{ ProjectMember : "deltar som"

&#x20;   Project ||--o{ ProjectMember : "har deltagare"

&#x20;   ApplicationUser ||--o{ Message : "tar emot"

&#x20;   ApplicationUser |o--o{ Message : "skickar"



&#x20;   ApplicationUser {

&#x20;       string Id PK "användarens id"

&#x20;       string Name "namn"

&#x20;       string Address "adress"

&#x20;       string ImagePath "sökväg till profilbild"

&#x20;       bool IsPrivate "privat profil"

&#x20;       bool IsActive "falskt om kontot avslutats"

&#x20;       int ProfileViews "antal besök på CV"

&#x20;   }

&#x20;   Competence {

&#x20;       int Id PK

&#x20;       string Name "kompetensens namn"

&#x20;   }

&#x20;   UserCompetence {

&#x20;       string UserId PK, FK "vem"

&#x20;       int CompetenceId PK, FK "vilken kompetens"

&#x20;   }

&#x20;   Education {

&#x20;       int Id PK

&#x20;       string UserId FK "vem"

&#x20;       string School "skola"

&#x20;       string Programme "program"

&#x20;       int StartYear "startår"

&#x20;       int EndYear "tomt om pågående"

&#x20;   }

&#x20;   Experience {

&#x20;       int Id PK

&#x20;       string UserId FK "vem"

&#x20;       string Employer "arbetsgivare"

&#x20;       string Role "roll"

&#x20;       int StartYear "startår"

&#x20;       int EndYear "tomt om pågående"

&#x20;   }

&#x20;   Project {

&#x20;       int Id PK

&#x20;       string CreatorId FK "vem som skapade"

&#x20;       string Title "titel"

&#x20;       string Description "beskrivning"

&#x20;       datetime CreatedAt "när det lades upp"

&#x20;   }

&#x20;   ProjectMember {

&#x20;       string UserId PK, FK "vem"

&#x20;       int ProjectId PK, FK "vilket projekt"

&#x20;   }

&#x20;   Message {

&#x20;       int Id PK

&#x20;       string ReceiverId FK "mottagare"

&#x20;       string SenderId FK "tomt om anonym"

&#x20;       string SenderName "avsändarens namn"

&#x20;       string Text "meddelandet"

&#x20;       datetime SentAt "när det skickades"

&#x20;       bool IsRead "läst eller inte"

&#x20;   }

```

