# Vynd Tracker Linking App - Coding Standards

## General Principles
- Write clean, readable, and maintainable code
- Follow SOLID principles and dependency injection patterns
- Use meaningful variable and method names
- Add inline comments for complex business logic only
- Prefer composition over inheritance
- Write unit tests for business logic

## .NET Backend Standards

### Project Structure
```
backend/
├── VyndTracker.Api/
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── DTOs/
│   ├── Validators/
│   ├── Configuration/
│   └── Extensions/
```

### Naming Conventions
- **Classes**: PascalCase (e.g., `TrackerService`)
- **Methods**: PascalCase (e.g., `GetTrackerByImeiAsync`)
- **Properties**: PascalCase (e.g., `ContainerNumber`)
- **Parameters**: camelCase (e.g., `imeiNumber`)
- **Private fields**: _camelCase (e.g., `_firestoreDb`)
- **Constants**: UPPER_CASE (e.g., `MAX_CONTAINER_LENGTH`)

### Code Style
- Use `async/await` for all I/O operations
- Always use explicit access modifiers
- Prefer `var` when type is obvious from right side
- Use nullable reference types
- Add XML documentation for public APIs
- Maximum line length: 120 characters

### Error Handling
- Use custom exceptions for business logic errors
- Return appropriate HTTP status codes
- Log errors with structured logging
- Never expose internal error details to client

## Angular Frontend Standards

### Project Structure
```
frontend/src/
├── app/
│   ├── core/
│   ├── shared/
│   ├── features/
│   ├── models/
│   └── services/
```

### Naming Conventions
- **Components**: kebab-case files, PascalCase class names
- **Services**: kebab-case files, PascalCase class names with Service suffix
- **Interfaces**: PascalCase with 'I' prefix (e.g., `ITracker`)
- **Properties**: camelCase
- **Methods**: camelCase
- **Constants**: UPPER_CASE

### Code Style
- Use TypeScript strict mode
- Prefer reactive programming with RxJS
- Use OnPush change detection strategy when possible
- Follow Angular style guide
- Use Angular Material for UI components
- Implement responsive design with CSS Grid/Flexbox

### Component Guidelines
- Keep components focused on single responsibility
- Use smart/dumb component pattern
- Implement proper lifecycle hooks
- Handle subscriptions properly (unsubscribe on destroy)

## Database Standards
- Use descriptive field names in camelCase
- Validate data before writing to Firestore
- Use transactions for multi-document updates
- Implement proper error handling for database operations
- Never delete data, use soft deletes if needed

## Security Standards
- Validate all inputs on both client and server
- Use HTTPS for all communications
- Implement proper CORS configuration
- Sanitize user inputs
- Use environment variables for sensitive configuration

## Testing Standards
- Write unit tests for all business logic
- Mock external dependencies
- Use descriptive test names
- Maintain minimum 80% code coverage
- Test error scenarios and edge cases