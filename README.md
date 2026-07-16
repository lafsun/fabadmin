# fabukule

<p align="center">
  <img src="banner.png" alt="Fabukule Banner" width="800" />
</p>

A light template and samples project built with [Fable Compiler](https://fable.io), featuring the [Elmish](https://elmish.github.io/) architecture and [React](https://react.dev/) for building functional, type-safe web applications in F#. It provides a foundational framework for AI-driven project development.

## Tech Stack

- **[F#](https://fsharp.org/)** — a functional-first .NET language
- **[Fable](https://fable.io/)** — F# to JavaScript compiler
- **[Elmish](https://elmish.github.io/)** — Model-View-Update (MVU) architecture for Fable applications
- **[React](https://react.dev/)** — UI rendering via Fable JSX and [feliz](https://fable-hub.github.io/Feliz/) or React bindings

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (with pnpm recommended)

### Install Dependencies

```bash
pnpm install
dotnet tool restore
```

### Development

```bash
pnpm dev
```

This starts the Vite dev server with hot module replacement.

### Build

```bash
pnpm build
```

## License

[MIT](LICENSE)

