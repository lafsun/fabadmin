module BabylonDemo

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers

// Babylon.js types
[<ImportMember("@babylonjs/core")>]
let Vector3: obj = jsNative

[<ImportMember("@babylonjs/core")>]
let Color3: obj = jsNative

[<ImportMember("@babylonjs/core")>]
let Color4: obj = jsNative

// react-babylonjs components
[<ImportMember("react-babylonjs")>]
let Engine: obj = jsNative

[<ImportMember("react-babylonjs")>]
let Scene: obj = jsNative

// Colors for the box
let private colors: obj[] = [|
    createNew Color3 (1.0, 0.3, 0.3)  // Red
    createNew Color3 (0.3, 0.3, 1.0)  // Blue
    createNew Color3 (0.3, 1.0, 0.3)  // Green
    createNew Color3 (1.0, 0.8, 0.0)  // Gold
    createNew Color3 (1.0, 0.4, 0.7)  // Pink
|]

let private colorNames: string[] = [| "Red"; "Blue"; "Green"; "Gold"; "Pink" |]

let private cssColors: string[] = [| "red"; "blue"; "green"; "gold"; "pink" |]

// Model
type Model = {
    ColorIndex: int
}

// Messages
type Msg =
    | NextColor

// Init
let init () =
    { ColorIndex = 0 }, Cmd.none

// Update
let update msg model =
    match msg with
    | NextColor ->
        { model with ColorIndex = (model.ColorIndex + 1) % colors.Length }, Cmd.none

// View
let view (model: Model) (dispatch: Msg -> unit) =
    let boxColor = colors[model.ColorIndex]
    let currentColorName = colorNames[model.ColorIndex]
    let currentCssColor = cssColors[model.ColorIndex]

    // Pre-compute Babylon.js values
    let cameraTarget = Vector3?Zero()
    let lightDir = Vector3?Up()
    let boxPos = createNew Vector3 (0.0, 1.0, 0.0)
    let clearColor = createNew Color4 (0.1, 0.1, 0.15, 1.0)
    let groundPos = createNew Vector3 (0.0, 0.0, 0.0)
    let ambientColor = createNew Color3 (0.3, 0.3, 0.3)

    JSX.jsx $"""
        import {{ Card, Button, Space, Typography, Tag }} from 'antd'
        import {{ Engine, Scene }} from 'react-babylonjs'

        <Card title="Babylon.js 3D Demo" style={{{{ width: '100%%' }}}}>
            <Space orientation="vertical" style={{{{ width: '100%%' }}}}>
                <Space>
                    <Typography.Text strong>Box Color:</Typography.Text>
                    <Tag color={currentCssColor}>{currentColorName}</Tag>
                    <Button type="primary" onClick={fun _ -> dispatch NextColor}>
                        Change Color
                    </Button>
                </Space>
                <div style={{{{ width: '100%%', height: '500px' }}}}>
                    <Engine antialias={{true}} adaptToDeviceRatio={{true}} canvasId="babylon-canvas">
                        <Scene clearColor={{clearColor}}>
                            <arcRotateCamera
                                name="camera"
                                target={{cameraTarget}}
                                alpha={{-3.14159 / 2.0}}
                                beta={{3.14159 / 4.0}}
                                radius={{8}}
                                lowerBetaLimit={{0.1}}
                                upperBetaLimit={{3.14159 / 2.0}}
                            />
                            <hemisphericLight
                                name="light"
                                intensity={{0.8}}
                                direction={{lightDir}}
                            />
                            <box name="box" position={{boxPos}} size={{2.0}}>
                                <standardMaterial name="box-mat" diffuseColor={{boxColor}} />
                            </box>
                            <ground name="ground" width={{8.0}} height={{8.0}}>
                                <standardMaterial name="ground-mat" diffuseColor={ambientColor} />
                            </ground>
                        </Scene>
                    </Engine>
                </div>
            </Space>
        </Card>
    """
    |> toReact
