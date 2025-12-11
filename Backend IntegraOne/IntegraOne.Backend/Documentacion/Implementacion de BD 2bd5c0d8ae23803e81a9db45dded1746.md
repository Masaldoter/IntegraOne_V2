# Implementacion de BD

Entity Framework Core

- Librerias
    
    Microsoft.EntityFrameworkCore
    Microsoft.EntityFrameworkCore.SqlServer
    Microsoft.EntityFrameworkCore.Tools-
    
- Genera el contexto desde tu BD:
    
    Scaffold-DbContext "Server=MASALDOTERGT.;Database=IntegraOneV2;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context IntegraContext
    
    Usuario=IntegraOne_User
    
    PASSWORD= 260618