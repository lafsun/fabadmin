module HomePage

open Elmish
open Elmish.Navigation
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers
open Routes

// Model
type Model = { Message: string }

type Msg =
    | NavigateTo of Routes.Route

// Init
let init (message: string) = 
    { Message = message }, Cmd.none

// Update
let update msg model =
    match msg with
    | NavigateTo route -> 
        model, Navigation.newUrl (Routes.parseRoute route)

// View - receives navigation dispatch from parent
let view (model: Model) (dispatch: Msg -> unit) =
    JSX.jsx $"""
        import {{ Card, Space, Button }} from 'antd'
        
        <Card title="Home Page" style={{{{ maxWidth: '600px', margin: '0 auto' }}}}>
            <p style={{{{ fontSize: '16px' }}}}>{model.Message}</p>
            <Space orientation="vertical" size="middle" style={{{{ marginTop: '16px' }}}}>
                <Button 
                    type="primary"
                    onClick={fun _ -> dispatch (NavigateTo Routes.Route.Counter)}
                >
                    Go to Counter
                </Button>
                <Button
                    onClick={fun _ -> dispatch (NavigateTo Routes.Route.Timer)}
                >
                    Go to Timer Demo
                </Button>
                <Button
                    onClick={fun _ -> dispatch (NavigateTo (Routes.Route.User "john"))}
                >
                    View User: john
                </Button>

                <Button
                    onClick={fun _ -> dispatch (NavigateTo (Routes.Route.Search ("react", Some "18")))}
                >
                    Search: react (age=18)
                </Button>
            </Space>
        </Card>
    """
    |> toReact
