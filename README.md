# fabukule

A template project built with [Fable Compiler](https://fable.io), featuring the [Elmish](https://elmish.github.io/) architecture and [React](https://react.dev/) for building functional, type-safe web applications in F#.

## Tech Stack

- **[F#](https://fsharp.org/)** — a functional-first .NET language
- **[Fable](https://fable.io/)** — F# to JavaScript compiler
- **[Elmish](https://elmish.github.io/)** — Model-View-Update (MVU) architecture for Fable applications
- **[React](https://react.dev/)** — UI rendering via JSX and `feliz` or React bindings
- **[Vite](https://vitejs.dev/)** — fast frontend build tooling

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

## Project Structure

```
├── public/          # Static assets
├── src/
│   ├── App.fs       # Main application component
│   └── *.fs         # F# source files
├── index.html       # Entry HTML
├── package.json     # Node.js dependencies
├── vite.config.js   # Vite configuration
└── dotnet-tools.json # .NET local tools manifest
```

## License

[MIT](LICENSE)

