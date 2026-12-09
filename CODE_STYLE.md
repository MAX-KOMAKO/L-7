# C# Code Style — Unity

Apply these rules to C# code in this project. **Must** denotes a requirement; **prefer** denotes a default that may be overridden when readability or an API contract warrants it. Favor clear, consistent code over mechanical compliance.

## 1. Member organization

- Order class members: **fields (including events) → constructors → properties → methods**. Skip absent groups.
- Within each group, order by accessibility: `public` → `protected internal` → `protected` → `internal` → `private protected` → `private`. This is a layout convention, not an accessibility hierarchy.
- Within each field accessibility group, prefer: `const` → `static readonly` → other `static` → instance `readonly` → other instance fields. Logical grouping may take precedence.
- Treat events as fields, preferably first among fields; grouping them with properties is also acceptable. Order events by accessibility within their subgroup.
- In `MonoBehaviour`, lifecycle callbacks may appear together at the beginning of the methods section, regardless of accessibility. Preferred **source-code order**: `Awake`, `OnEnable`, `Start`, `Update`, `FixedUpdate`, `LateUpdate`, `OnDisable`, `OnDestroy`. This does **not** describe execution order. Group other Unity callbacks logically. Apply normal accessibility ordering to the remaining methods.

## 2. Formatting and spacing

- Indent with **4 spaces**, not tabs. Use **Allman braces** (opening `{` on a new line).
- **Always use braces** for `if`, `else`, `for`, `foreach`, `while`, `do`, and other control-flow bodies, including single statements.
- Put a space after control-flow keywords (`if (condition)`) and around binary operators (`a + b`, `x == y`).
- **Never use more than one consecutive blank line.** Use one blank line between methods, between `switch` case groups, and around distinct control-flow blocks when surrounded by other statements.
- Separate logical stages in long methods with blank lines. Do not insert blank lines immediately after `{` or immediately before `}` just to satisfy spacing rules.
- Split long conditions, parameter lists, and argument lists across lines with consistent indentation.
- Prefer enforcing mechanical formatting with a repository-root `.editorconfig` (example below); it does not replace semantic rules.

```editorconfig
root = true

[*.cs]
indent_style = space
indent_size = 4
csharp_new_line_before_open_brace = all
csharp_space_after_keywords_in_control_flow_statements = true
csharp_space_around_binary_operators = before_and_after
csharp_indent_case_contents = true
csharp_prefer_braces = true:warning
```

## 3. Accessibility, serialization, and immutability

- **Write access modifiers explicitly** for declarations that permit them. In interfaces, `public` may be omitted for ordinary public members; specify modifiers for non-public interface members.
- For fields shown in the Unity Inspector, **prefer `[SerializeField] private`** over `public` used only for serialization. Expose access through a property or method when needed. Public/protected fields are allowed when justified.
- **Prefer `readonly`** when a field is assigned at declaration or in a constructor and should not be reassigned, especially constructor-injected dependencies. `readonly` does not make referenced objects immutable. Do not use it for fields that Unity serialization, Unity lifecycle logic, or ordinary code must reassign.

## 4. Naming

### General

- Local variables and parameters: **`camelCase`** (`canMerge`, `playerMoney`).
- Names must communicate purpose precisely: preserve singular/plural meaning (`coin` vs. `coins`), avoid unclear abbreviations, and prefer descriptive words.
- Types, fields, and properties generally use nouns; methods generally use verbs or verb phrases. Boolean predicates are an exception.
- Avoid redundant class names in member names: `Character.Move()`, not `Character.CharacterMove()`.
- Avoid vague class names such as `GameManager` or `GameController` when a specific responsibility can be named. Such names are acceptable for genuinely narrow, well-defined roles.

### Fields and constants

- `public`, `protected`, `internal`, and `protected internal` fields: **`PascalCase`** (`public bool CanMerge`).
- `private` and `private protected` fields: **`_camelCase`** (`private int _coins`). Be consistent in any ambiguous case.
- **All properties and constants use `PascalCase`**, regardless of accessibility (`MaxHealth`, `CoinCount`).

### Types, methods, and interfaces

- Classes, structs, methods, interfaces, and enums: **`PascalCase`**.
- Interface names **must start with `I`** and describe a role, contract, or ability (`IAudioService`, `IDamageable`, `ICanDie`). Do not force awkward adjective forms.
- Prefer **singular** names for regular enums (`WeaponType`, `CharacterState`) and **plural** names for combinable `[Flags]` enums (`DamageTypes`, `InputFlags`).

### Boolean members and operations

- Prefer `Is`, `Can`, or `Has` for boolean predicates, both methods and properties: `IsEmpty()`, `CanMerge()`, `HasTarget`.
- Avoid vague `Check...()` for a method that only tests a condition and returns `bool`. If a method also performs an action, name that action explicitly.
- Use `Try...` for operations that may fail and report success through a `bool`: `TryBuild()`, `TryGetTarget(out target)`.

### Events and callbacks

- Name events for **something that has happened**, usually past tense: `Killed`, `Died`, `HealthChanged`, `DamageTaken`.
- Prefer `On...` for handlers (`OnKilled`, `OnHealthChanged`), but omit it when a more descriptive action name is clearer.
- Name event parameters by meaning (`newHealth`, `damage`, `target`); keep event delegate/argument patterns consistent within each subsystem.

### Async methods

- Prefer an **`Async` suffix** for methods returning `Task`, `Task<T>`, `UniTask`, `UniTask<T>`, or equivalent asynchronous results (`LoadSceneAsync`).
- Exceptions are allowed when an external API, framework callback, or implemented contract fixes the name.

## 5. Conditions and control flow

- When checking a boolean for false, **use `== false`, not `!`**:

```csharp
if (canMerge == false)
{
    return;
}
```

- For complex `if` conditions, extract meaningful predicates into clearly named methods/properties **if that improves readability**; otherwise split the condition across lines.
- Prefer **guard clauses** (`return`, `continue`, etc.) to avoid unnecessary nesting. Do not fragment already-simple code into excessive checks.

```csharp
private void Attack(Target target)
{
    if (target == null)
    {
        return;
    }

    if (CanAttack(target) == false)
    {
        return;
    }

    ApplyDamage(target);
}
```

## 6. Literals, calculations, and reuse

- Replace **unexplained numeric literals** with named constants, fields, or local variables. Literal `0`, `1`, `-1`, and other contextually obvious values are acceptable; so are self-explanatory formula coefficients where naming would reduce clarity.
- **Prefer calculating values before formatting output** (logs, UI text, etc.), instead of embedding calculations in output expressions.

```csharp
float finalDamage = baseDamage * damageMultiplier;
Debug.Log($"Damage: {finalDamage}");
```

- Avoid duplicated **business or gameplay logic**. Extract repeated logic into methods/classes when it simplifies maintenance.
- Do **not** add helper classes, methods, wrappers, or abstraction layers solely to eliminate a few identical lines or satisfy a rule. Prefer the clearest direct implementation.

## 7. Files and namespaces

- Prefer **one primary type per file**, with the filename matching it (`PlayerMovement.cs` → `PlayerMovement`). Small nested or closely related helper types may share a file when clearer.
- Use namespaces aligned with project subsystems and, where practical, folder structure. Avoid unnecessary nesting. **Do not invent the project's root namespace**; use its existing convention.
- Default to **block-scoped namespaces with Allman braces** for Unity compatibility and consistency. Do not mix namespace styles without a reason.

```csharp
namespace Game.Combat
{
    public class DamageCalculator
    {
    }
}
```
