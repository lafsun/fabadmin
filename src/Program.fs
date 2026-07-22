module Program

open Elmish
open Elmish.React
open Elmish.UrlParser
open Elmish.Navigation

// Model - Parent model contains child models
type Model = {
    Route: Routes.Route
    Counter: Counter.Model
    Timer: Timer.Model
    MyIP: MyIP.Model
    PixiDemo: PixiDemo.Model
    EChartsDemo: EChartsDemo.Model
    BabylonDemo: BabylonDemo.Model
    Home: HomePage.Model
    UserProfile: UserProfile.Model
    SearchPage: SearchPage.Model
    Layout: AppLayout.Model
}

let urlUpdate (result: Option<Routes.Route>) model =
    match result with
    | Some route ->
        let model, cmd =
            match route with
            | Routes.Route.User userName -> 
                model, Cmd.batch [
                    Cmd.ofMsg (AppTypes.Msg.UserMsg (UserProfile.InputUserName userName))
                    Cmd.ofMsg (AppTypes.Msg.UserMsg (UserProfile.GetUserInfo userName))]
            | Routes.Route.Search (query, ageOpt) -> 
                let searchModel, searchCmd = SearchPage.init query ageOpt
                { model with SearchPage = searchModel }, searchCmd
            | _ -> model, Cmd.none
        { model with Route = route }, cmd
    | None ->
        model, Navigation.modifyUrl "/"

// Init - initialize child models
let init (result: Routes.Route option) =
    let counter, counterCmd = Counter.init ()
    let timer, timerCmd = Timer.init ()
    let myIP, myIPCmd = MyIP.init ()
    let pixiDemo, pixiDemoCmd = PixiDemo.init ()
    let eChartsDemo, eChartsDemoCmd = EChartsDemo.init ()
    let babylonDemo, babylonDemoCmd = BabylonDemo.init ()
    let homePage, homePageCmd = HomePage.init "Welcome to Fable + Elmish Router!"
    let userprofile, userprofileCmd = UserProfile.init ""
    let searchModel, searchCmd = SearchPage.init "" None
    let layout, layoutCmd = AppLayout.init ()

    let model, cmd =
        urlUpdate result
            { 
            Route = Routes.Route.Home
            Counter = counter
            Timer = timer
            MyIP = myIP
            PixiDemo = pixiDemo
            EChartsDemo = eChartsDemo
            BabylonDemo = babylonDemo
            Home = homePage
            UserProfile = userprofile
            SearchPage = searchModel
            Layout = layout }

    model, Cmd.batch [
        cmd
        Cmd.map AppTypes.Msg.UserMsg userprofileCmd
        Cmd.map AppTypes.Msg.SearchMsg searchCmd
        Cmd.map AppTypes.Msg.CounterMsg counterCmd
        Cmd.map AppTypes.Msg.TimerMsg timerCmd
        Cmd.map AppTypes.Msg.MyIPMsg myIPCmd
        Cmd.map AppTypes.Msg.PixiDemoMsg pixiDemoCmd
        Cmd.map AppTypes.Msg.EChartsDemoMsg eChartsDemoCmd
        Cmd.map AppTypes.Msg.BabylonDemoMsg babylonDemoCmd
        Cmd.map AppTypes.Msg.HomeMsg homePageCmd
        Cmd.map AppTypes.Msg.AppLayoutMsg layoutCmd
    ]
    
// Update - delegate to children when needed
let update msg model =
    match msg with
    // Delegate to child components  
    | AppTypes.Msg.CounterMsg counterMsg ->
        let res, cmd = Counter.update counterMsg model.Counter
        { model with Counter = res }, Cmd.map AppTypes.Msg.CounterMsg cmd
    
    | AppTypes.Msg.TimerMsg timerMsg ->
        let res, cmd = Timer.update timerMsg model.Timer
        { model with Timer = res }, Cmd.map AppTypes.Msg.TimerMsg cmd
    
    | AppTypes.Msg.MyIPMsg myIPMsg ->
        let res, cmd = MyIP.update myIPMsg model.MyIP
        { model with MyIP = res }, Cmd.map AppTypes.Msg.MyIPMsg cmd
    
    | AppTypes.Msg.PixiDemoMsg pixiDemoMsg ->
        let res, cmd = PixiDemo.update pixiDemoMsg model.PixiDemo
        { model with PixiDemo = res }, Cmd.map AppTypes.Msg.PixiDemoMsg cmd
    
    | AppTypes.Msg.EChartsDemoMsg eChartsDemoMsg ->
        let res, cmd = EChartsDemo.update eChartsDemoMsg model.EChartsDemo
        { model with EChartsDemo = res }, Cmd.map AppTypes.Msg.EChartsDemoMsg cmd
    
    | AppTypes.Msg.BabylonDemoMsg babylonDemoMsg ->
        let res, cmd = BabylonDemo.update babylonDemoMsg model.BabylonDemo
        { model with BabylonDemo = res }, Cmd.map AppTypes.Msg.BabylonDemoMsg cmd
    
    | AppTypes.Msg.HomeMsg homeMsg ->
        let res, cmd = HomePage.update homeMsg model.Home
        { model with Home = res }, Cmd.map AppTypes.Msg.HomeMsg cmd

    | AppTypes.Msg.UserMsg userMsg ->
        let res, cmd = UserProfile.update userMsg model.UserProfile
        { model with UserProfile = res }, Cmd.map AppTypes.Msg.UserMsg cmd
    | AppTypes.Msg.SearchMsg searchMsg ->
        let res, cmd = SearchPage.update searchMsg model.SearchPage
        { model with SearchPage = res }, Cmd.map AppTypes.Msg.SearchMsg cmd
    
    | AppTypes.Msg.AppLayoutMsg layoutMsg ->
        let res, cmd = AppLayout.update layoutMsg model.Layout
        { model with Layout = res }, Cmd.map AppTypes.Msg.AppLayoutMsg cmd

// View
let view model dispatch =
    let content =
        match model.Route with
        | Routes.Route.Home -> 
            HomePage.view model.Home (AppTypes.Msg.HomeMsg >> dispatch)
        
        | Routes.Route.Counter -> 
            Counter.view model.Counter (AppTypes.Msg.CounterMsg >> dispatch)
        
        | Routes.Route.Timer -> 
            Timer.view model.Timer (AppTypes.Msg.TimerMsg >> dispatch)
        
        | Routes.Route.MyIP -> 
            MyIP.view model.MyIP (AppTypes.Msg.MyIPMsg >> dispatch)
        
        | Routes.Route.PixiDemo -> 
            PixiDemo.view model.PixiDemo (AppTypes.Msg.PixiDemoMsg >> dispatch)
        
        | Routes.Route.EChartsDemo -> 
            EChartsDemo.view model.EChartsDemo (AppTypes.Msg.EChartsDemoMsg >> dispatch)
        
        | Routes.Route.BabylonDemo -> 
            BabylonDemo.view model.BabylonDemo (AppTypes.Msg.BabylonDemoMsg >> dispatch)
        
        | Routes.Route.User userName ->
            UserProfile.view model.UserProfile (AppTypes.Msg.UserMsg >> dispatch)
        
        | Routes.Route.Search (query, ageOpt) ->
            SearchPage.view model.SearchPage (AppTypes.Msg.SearchMsg >> dispatch)

    // Wrap content with Layout
    AppLayout.view model.Layout (AppTypes.Msg.AppLayoutMsg >> dispatch) model.Route content

// Timer subscription
let timerSub intervalMs =
    let start dispatch =
        let intervalId = Fable.Core.JS.setInterval (fun () -> dispatch (AppTypes.Msg.TimerMsg (Timer.Tick System.DateTime.Now))) intervalMs
        { new System.IDisposable with member _.Dispose() = Fable.Core.JS.clearInterval intervalId }
    start

// Subscription function
let subscribe model =
    match model.Route with
    | Routes.Route.Timer when model.Timer.IsRunning ->
        let intervalMs = model.Timer.IntervalMs
        let subId = ["timer"; string intervalMs]
        [ subId, timerSub intervalMs ]
    | _ -> []

// Program with routing
Program.mkProgram init update view
|> Program.withSubscription subscribe
|> Program.toNavigable (parsePath Routes.routeParser) urlUpdate
|> Program.withReactSynchronous "root"  // use synchronous rendering to solve input method problem
|> Program.run
