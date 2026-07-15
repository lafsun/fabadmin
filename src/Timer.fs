module Timer

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers

// Model
type Model = { 
    CurrentTime: System.DateTime
    TickCount: int
    IsRunning: bool
    IntervalMs: int
}

// Messages
type Msg =
    | Tick of System.DateTime
    | ToggleTimer
    | ChangeInterval of int

// Timer subscription
let timerSubscription intervalMs =
    let start dispatch =
        let intervalId = JS.setInterval (fun _ -> dispatch (Tick System.DateTime.Now)) intervalMs
        { new System.IDisposable with
            member _.Dispose() = JS.clearInterval intervalId }
    start

// Subscribe function - only run when timer is running
let subscribe model =
    if model.IsRunning then
        [ ["timer"; string model.IntervalMs], timerSubscription model.IntervalMs ]
    else
        []

// Init
let init () = 
    { CurrentTime = System.DateTime.Now
      TickCount = 0
      IsRunning = false
      IntervalMs = 1000 }, 
    Cmd.none

// Update
let update msg model =
    match msg with
    | Tick time -> 
        { model with 
            CurrentTime = time
            TickCount = model.TickCount + 1 
        }, Cmd.none
    
    | ToggleTimer ->
        { model with IsRunning = not model.IsRunning }, Cmd.none
    
    | ChangeInterval ms ->
        { model with IntervalMs = ms }, Cmd.none

// View
let view (model: Model) (dispatch: Msg -> unit) =
    let tagColor = if model.IsRunning then "green" else "red"
    let statusText = if model.IsRunning then "Running" else "Stopped"
    let buttonText = if model.IsRunning then "Pause" else "Start"
    let buttonType = if model.IsRunning then "default" else "primary"
    let cardTitle = if model.IsRunning then "Timer Demo (Running)" else "Timer Demo (Stopped)"
    let currentTime = string model.CurrentTime
    let sliderOnChange = fun value -> dispatch (ChangeInterval value)
    let buttonOnClick = fun _ -> dispatch ToggleTimer
    
    JSX.jsx $"""
        import {{ Card, Button, Space, Statistic, Tag, Slider }} from 'antd'
        
        <Card title={cardTitle} style={{{{ maxWidth: '500px' }}}}>
            <Space orientation="vertical" size="large" style={{{{ width: '100%%' }}}}>
                <Statistic 
                    title="Current Time"
                    value={currentTime}
                />
                
                <Statistic 
                    title="Tick Count"
                    value={model.TickCount}
                />
                
                <Space>
                    <Tag color={tagColor}>
                        {statusText}
                    </Tag>
                    <Tag>Interval: {model.IntervalMs}ms</Tag>
                </Space>
                
                <Space>
                    <Button 
                        type={buttonType}
                        onClick={buttonOnClick}
                    >
                        {buttonText}
                    </Button>
                </Space>
                
                <div>
                    <div style={{{{ marginBottom: '8px' }}}}>
                        Interval: {model.IntervalMs}ms
                    </div>
                    <Slider
                        min={100}
                        max={5000}
                        step={100}
                        value={model.IntervalMs}
                        onChange={sliderOnChange}
                        disabled={model.IsRunning}
                    />
                </div>
            </Space>
        </Card>
    """
    |> toReact
