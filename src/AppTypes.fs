module AppTypes


open Routes

// Parent messages - Counter.Msg will be passed through directly
type Msg =
    | CounterMsg of Counter.Msg
    | TimerMsg of Timer.Msg
    | MyIPMsg of MyIP.Msg
    | PixiDemoMsg of PixiDemo.Msg
    | HomeMsg of HomePage.Msg
    | UserMsg of UserProfile.Msg
    | SearchMsg of SearchPage.Msg
    | AppLayoutMsg of AppLayout.Msg
