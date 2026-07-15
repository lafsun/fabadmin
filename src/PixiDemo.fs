module PixiDemo

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers

[<ImportMember("react")>]
let useCallback (callback: obj -> unit, deps: seq<obj>): obj = jsNative

[<ImportMember("@pixi/react")>]
let Application: obj = jsNative

[<ImportMember("@pixi/react")>]
let extend(obj: obj) = jsNative

[<ImportMember("pixi.js")>]
let Container:obj = jsNative

[<ImportMember("pixi.js")>]
let Graphics:obj = jsNative

[<ImportMember("pixi.js")>]
let Sprite:obj = jsNative

[<ImportMember("pixi.js")>]
let Assets:obj = jsNative

// Model
type Model = {
    Rotation: float
    Scale: float
    Color: string
    Texture: obj option  // 存储加载的纹理
}

// Messages
type Msg =
    | Rotate
    | ScaleUp
    | ScaleDown
    | ChangeColor of string
    // | LoadTexture
    | TextureLoaded of obj

let loadTexture () =
    promise {
        return! Assets?load("https://pixijs.com/assets/bunny.png")
    }

// Init
let init () = 
    { Rotation = 0.0
      Scale = 1.0
      Color = "#FF6B6B"
      Texture = None }, 
    Cmd.OfPromise.perform loadTexture () TextureLoaded


// Update
let update msg model =
    match msg with
    | Rotate ->
        { model with Rotation = model.Rotation + 0.1 }, Cmd.none
    
    | ScaleUp ->
        { model with Scale = model.Scale + 0.1 }, Cmd.none
    
    | ScaleDown ->
        if model.Scale > 0.2 then
            { model with Scale = model.Scale - 0.1 }, Cmd.none
        else
            model, Cmd.none
    
    | ChangeColor color ->
        { model with Color = color }, Cmd.none
    
    | TextureLoaded texture ->
        { model with Texture = Some texture }, Cmd.none

// View
let view (model: Model) (dispatch: Msg -> unit) =
    let rotation = model.Rotation
    let scale = model.Scale
    let color = model.Color
    let onRotate = fun _ -> dispatch Msg.Rotate
    let onScaleUp = fun _ -> dispatch Msg.ScaleUp
    let onScaleDown = fun _ -> dispatch Msg.ScaleDown
    let onColorChange = fun value -> dispatch (Msg.ChangeColor value)
    
    
    // 计算 Sprite 元素
    let spriteElement = 
        match model.Texture with
        | Some t -> JSX.jsx $"<pixiSprite texture={{t}} x={{350}} y={{350}} />"
        | None -> null
    
    let drawCallback (graphics: obj) =
        graphics?clear()
        // PixiJS v8 新 API：使用 fill 替代 beginFill/endFill
        graphics?rect(0, 0, 100, 100)
        graphics?fill(0x00ff00)
        graphics?circle(150, 50, 30)
        graphics?fill(0xff0000)
        
    extend(createObj [ "Container" ==> Container; "Graphics" ==> Graphics; "Sprite" ==> Sprite])



    JSX.jsx $"""
        import {{ Card }} from 'antd'
        import {{ Application }} from '@pixi/react'
        <Card title="PixiJS Demo" style={{{{ width: '100%%' }}}}>
            <Application>
                <pixiContainer x={{100}} y={{100}}>
                    <pixiGraphics draw={drawCallback} />
                    {spriteElement}
                </pixiContainer>
            </Application>
        </Card>
    
    """
    |> toReact
