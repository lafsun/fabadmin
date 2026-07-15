module JSXHelpers

open Fable.Core

/// Helper function to convert JSX.Element to React element
let inline toReact (el: JSX.Element) = unbox el
