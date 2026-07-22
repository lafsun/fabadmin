module Routes
open Elmish.UrlParser

// Route definitions
type Route =
    | Home
    | Counter
    | Timer
    | MyIP
    | PixiDemo
    | EChartsDemo
    | BabylonDemo
    | User of string
    | Search of string * string option

// Route parser
let routeParser : Parser<Route->Route, _> =
    oneOf
        [ map Home top
          map Counter (s "counter")
          map Timer (s "timer")
          map MyIP (s "myip")
          map PixiDemo (s "pixi")
          map EChartsDemo (s "echarts")
          map BabylonDemo (s "babylon")
          map User (s "user" </> str)
          map (fun name age -> Search(name, age)) (s "search" </> str <?> stringParam "age") ]

/// Convert a Route to its URL string representation
let parseRoute (route: Route) : string =
    match route with
    | Home -> "/"
    | Counter -> "/counter"
    | Timer -> "/timer"
    | MyIP -> "/myip"
    | PixiDemo -> "/pixi"
    | EChartsDemo -> "/echarts"
    | BabylonDemo -> "/babylon"
    | User name -> $"/user/{name}"
    | Search (query, ageOpt) ->
        match ageOpt with
        | Some age -> $"/search/{query}?age={age}"
        | None -> $"/search/{query}"
