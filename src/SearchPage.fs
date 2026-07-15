module SearchPage

open Fable.Core
open Fable.Core.JsInterop
open Elmish
open JSXHelpers

// Model
type Model = { 
    Query: string
    Age: string option 
}

// Messages
type Msg = unit

// Init
let init (query: string) (age: string option) = 
    { Query = query; Age = age }, Cmd.none

// Update
let update msg model =
    model, Cmd.none

// View
let view (model: Model) (_: Msg -> unit) =
    let ageText = model.Age |> Option.defaultValue "Not specified"
    
    JSX.jsx $"""
        import {{ Card, Descriptions }} from 'antd'
        
        <Card title="Search Results" style={{{{ maxWidth: '600px', margin: '40px auto' }}}}>
            <Descriptions title="Search Parameters" bordered>
                <Descriptions.Item label="Query">{model.Query}</Descriptions.Item>
                <Descriptions.Item label="Age (Query Param)">{ageText}</Descriptions.Item>
            </Descriptions>
            
            <p style={{{{ marginTop: '16px' }}}}>Both path and query parameters captured!</p>
        </Card>
    """
    |> toReact
