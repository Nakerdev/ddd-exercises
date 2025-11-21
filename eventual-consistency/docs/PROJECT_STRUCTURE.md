# Project Structure: Separate Projects vs Folders

## Advantages of Separate Projects

### 1. **Compiler-Enforced Dependency Rules**
- The compiler **physically prevents** Domain from having dependencies on Infrastructure or Application
- With folders, nothing stops you from doing `using Infrastructure;` from Domain - it's only team discipline
- **Example**: If you try to reference Entity Framework in Domain.csproj, the build will fail immediately

### 2. **Explicit and Visible Dependencies**
- References in `.csproj` files make dependencies between layers **explicit and visible**
- Easy to detect architecture violations by reviewing project files
- Tools like ArchUnit or NetArchTest can validate this automatically

### 3. **Independent Reusability and Deployment**
- You can **publish Domain as a NuGet package** and share it across multiple applications
- Different bounded contexts can reference only Domain without dragging Infrastructure along
- You can have multiple APIs (Web, Console, Functions) sharing Application and Infrastructure

### 4. **More Efficient Incremental Build and Testing**
- If you only change Application, you don't need to recompile Infrastructure
- CI/CD can cache and reuse unmodified artifacts
- Faster tests: you can run only Domain tests without loading the rest

### 5. **Team Collaboration**
- Different teams can work on different projects with fewer merge conflicts
- Smaller, more focused pull requests on a specific layer
- Clear ownership: "this team maintains Domain, that one maintains Infrastructure"

### 6. **Business Knowledge Protection**
- Domain remains completely isolated from technical details
- **Impossible** for someone to accidentally add `DbContext` or `HttpClient` in a domain entity
- The domain model is portable and testable without external dependencies

## Disadvantages (Minor)

- More `.csproj` files to maintain
- Slightly more complex IDE navigation
- Refactorings that cross projects require changes in multiple files

## Conclusion

For **DDD and Clean Architecture exercises**, separate projects are **highly recommended** because they make it impossible to accidentally violate architectural rules. Physical separation reinforces the concepts you're learning.

---

### Dependency Flow

```
Api → Application → Domain
  ↘     ↓
   Infrastructure → Domain

EventContracts ← Application
               ← Infrastructure
```

**Key Rules:**
- Domain has **zero dependencies** (pure business logic)
- Application depends only on Domain and EventContracts
- Infrastructure depends on Domain, Application, and EventContracts
- Api depends on Application and Infrastructure (composition root)
