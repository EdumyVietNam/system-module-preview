# Hướng dẫn Testing

## Mức độ Verification

### Level 1: Markdown-only
- Không cần build
- Dùng cho documentation changes, README, docs/

### Level 2: Narrow C#
- Build project: `dotnet build {project}.csproj`
- Dùng cho single file changes không ảnh hưởng dependency

### Level 3: API / Service
- Build + test: `dotnet build && dotnet test`
- Dùng cho controller/service changes
- Chạy unit tests cho service layer
- Chạy integration tests cho controller (nếu có)

### Level 4: Entity / Migration
- Build, inspect migration diff: `dotnet ef migrations script`
- Kiểm tra migration có tạo đúng schema không
- Dùng cho entity changes

### Level 5: Full test suite
- `dotnet build && dotnet test --configuration Release`
- Dùng cho cross-module changes, risky refactoring

## Test Project Structure (Future)

```
Tests/
├── UnitTests/
│   ├── Services/
│   │   ├── AuthenticationServiceTests.cs
│   │   └── TokenServiceTests.cs
│   └── Helpers/
├── IntegrationTests/
│   ├── Controllers/
│   │   ├── AuthControllerTests.cs
│   │   ├── GoogleControllerTests.cs
│   │   └── UserControllerTests.cs
│   └── Fixtures/
│       └── TestDbContextFixture.cs
```

## Test Conventions (khi viết test)
- Framework: xUnit
- Mocking: Moq / NSubstitute
- Naming: `{MethodName}_Should_{Expected}_When_{Condition}`
- Arrange-Act-Assert pattern
- Test DbContext: InMemory provider hoặc Testcontainers
