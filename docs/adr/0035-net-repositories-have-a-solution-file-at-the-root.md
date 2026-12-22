---
id: 35
title: .NET repositories have a solution file at the root
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:build
---

# .NET repositories have a solution file at the root

## Context and Problem Statement

Tooling and CI need one solution to build; a solution file was the only DotDoctor check worth keeping.

## Decision Outcome

A .NET repository holds a `.sln` or `.slnx` at its root.

```virgil
checks:
  - builtin: solution-file
```

## Consequences

- A repository with no csproj is not judged.
- Ported from DotDoctor.
