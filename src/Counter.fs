module Counter

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers

// Model
type Model = { Count: int }

// Messages - use the same shape as AppTypes.CounterMsg
type Msg =
    | Increment
    | Decrement
    | Reset

// Init
let init () = 
    { Count = 0 }, Cmd.none

// Update
let update msg model =
    match msg with
    | Increment -> { model with Count = model.Count + 1 }, Cmd.none
    | Decrement -> { model with Count = model.Count - 1 }, Cmd.none
    | Reset -> { model with Count = 0 }, Cmd.none

// View
let view (model: Model) (dispatch: Msg -> unit) =
    JSX.jsx $"""
        import {{ Button, Space, Card, Statistic }} from 'antd'
        
        <Card title="Counter Component" style={{{{ maxWidth: '400px' }}}}>
            <Statistic 
                title="Count" 
                value={model.Count}
                styles={{{{ content: {{ color: model.Count >= 0 ? '#52c41a' : '#ff4d4f' }} }}}}
            />
            
            <Space style={{{{ marginTop: '16px' }}}} orientation="horizontal">
                <Button 
                    type="primary"
                    onClick={fun _ -> dispatch Increment}
                >
                    +
                </Button>
                
                <Button
                    onClick={fun _ -> dispatch Decrement}
                >
                    -
                </Button>
                
                <Button
                    danger
                    onClick={fun _ -> dispatch Reset}
                >
                    Reset
                </Button>
            </Space>
        </Card>
    """
    |> toReact
