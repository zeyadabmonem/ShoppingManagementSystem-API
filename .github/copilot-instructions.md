# Git Commit Message Guidelines

When generating Git commit messages, follow these rules strictly.

## 1. Commit Format

Use Conventional Commits:

`<type>(<scope>): <summary>`

Supported types:
- `feat`: Introduces a new feature.
- `fix`: Fixes a bug or incorrect behavior.
- `refactor`: Improves code structure without changing behavior.
- `perf`: Improves performance.
- `test`: Adds or modifies tests.
- `docs`: Documentation changes.
- `build`: Build system or dependency changes.
- `ci`: CI/CD configuration changes.
- `chore`: Maintenance tasks that do not fit other categories.

The scope is optional. Include it only when it adds meaningful context.

## 2. Subject Line

- Keep the subject concise, professional, and focused on the primary concept.
- Describe the overall purpose of the commit, not individual implementation details.
- Avoid vague summaries such as "update code", "fix issues", or "add changes".
- Do not list modified files, methods, classes, or individual operations in the subject.
- Use imperative mood.
- Do not end the subject with a period.

## 3. Commit Description

- Explain the main concept behind the changes.
- Describe related concepts or responsibilities introduced, modified, or improved.
- Focus on WHAT changed and WHY it matters, rather than HOW every line was implemented.
- Keep the description concise and meaningful, usually 1–3 sentences.
- Avoid unnecessary implementation details, repetitive statements, and generic filler.
- Do not simply repeat the subject using different words.

## 4. Accuracy

- Analyze all staged changes before generating a message.
- Base the message strictly on the actual changes.
- Never assume functionality that is not present in the staged changes.
- If changes cover multiple related files or components, identify their common purpose and summarize them as one coherent change.
- If changes are unrelated, do not force them into an inaccurate summary.

## 5. Output Quality

- Always prioritize clarity, precision, and professional engineering language.
- Avoid exaggerated wording, marketing language, and AI-generated filler.
- Do not mention trivial code edits unless they represent a meaningful change.
- Do not include alternative commit messages or explanations unless explicitly requested.
- Output only the final commit message.

## 6. Examples

Good:

`feat(auth): introduce refresh token support`

Add refresh token generation and validation to the authentication flow. Support token renewal to maintain authenticated sessions.

Good:

`refactor(orders): simplify order processing`

Restructure order handling to improve separation of responsibilities and maintainability.

Good:

`fix(payments): handle failed payment transactions`

Correct payment failure handling and ensure transaction state remains consistent.

Bad:

`feat: update some files`

`fix: change variable names and modify methods`

`refactor: make the code better`

The goal is to maintain a clean, consistent, meaningful Git history that communicates the purpose of each commit at a glance.