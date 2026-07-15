module UserProfile

open Fable.Core
open Fable.Core.JsInterop
open Elmish
open JSXHelpers

[<ImportMember("react")>]
let useState: obj -> (obj * (obj -> unit)) = jsNative

// API Response Model
type UserInfo = {
    username: string
    uuid: string
    skin_url: string
}
// Model
type Model = {
    UserName: string
    UserInfo: UserInfo option
    Error: string option
    IsLoading: bool  // 添加 loading 状态
}

// Messages
type Msg =
| GetUserInfo of string
| UserInfoLoaded of UserInfo
| FetchError of exn
| InputUserName of string

// API Call
let fetchUserInfo (username: string) : JS.Promise<UserInfo> =
    promise {
        if username = "" then
            return createEmpty
        else
            try
            let! response = Fetch.fetch $"https://uapis.cn/api/v1/game/minecraft/userinfo?username={username}" []
            if not response.Ok then
                // 404 或其他错误
                let! text = response.text()
                failwithf "Failed to fetch user info: %d %s" (int response.Status) text
            let! json = response.json<UserInfo>()
            return json
            with error ->
                // 网络错误或其他异常
                return raise error
    }

// Init
let init (userName: string) =
    let model = { UserName = userName; UserInfo = None; Error = None; IsLoading = false }
    // 自动触发 API 请求
    model,
        if userName <> "" then
            Cmd.ofMsg (GetUserInfo userName)
        else
            Cmd.none

// Update
let update msg model =
    match msg with
    | GetUserInfo username -> 
        { model with IsLoading = true }, 
        Cmd.OfPromise.either fetchUserInfo username UserInfoLoaded FetchError
    | UserInfoLoaded userInfo -> 
        { model with UserInfo = Some userInfo; Error = None; IsLoading = false }, 
        Cmd.none
    | FetchError error ->
        { model with
            Error = Some error.Message
            IsLoading = false },
        Cmd.none
    | InputUserName username ->
        { model with UserName = username }, Cmd.none


let inline showModelError(model: Model) =
    match model.Error with
    | Some error -> JSX.jsx $"""<Alert type="error" title="Error" description={error} />"""
    | None -> null


// View
let view (model: Model) (dispatch: Msg -> unit) =
    JSX.jsx $"""
        import {{ Card, Descriptions, Button, Input, Alert }} from 'antd'

        <Card title="User Profile" style={{{{ maxWidth: '600px', margin: '40px auto' }}}}>
            <Input
                placeholder="Username"
                value={model.UserName}
                onChange={fun (e: Browser.Types.Event) ->
                    dispatch (InputUserName e.target?value)
                }
            />
            <Button 
                type="primary" 
                disabled={model.UserName = "" || model.IsLoading}
                loading={model.IsLoading}
                onClick={fun _ -> dispatch (GetUserInfo model.UserName)}
            >
                {if model.IsLoading then "Loading..." else "Get MC User Info"}
            </Button>
            <Descriptions title="User Information" bordered>
                <Descriptions.Item label="Username">{model.UserName}</Descriptions.Item>
                <Descriptions.Item label="Route Param">Extracted from URL</Descriptions.Item>
                <Descriptions.Item label="Full URL">{"/user/" + model.UserName}</Descriptions.Item>
                <Descriptions.Item label="UUID">{model.UserInfo |> Option.map (fun info -> info.uuid) |> Option.defaultValue ""}</Descriptions.Item>
                <Descriptions.Item label="Skin URL">{model.UserInfo |> Option.map (fun info -> info.skin_url) |> Option.defaultValue ""}</Descriptions.Item>
            </Descriptions>

            <p style={{{{ marginTop: '16px' }}}}>Route parameter successfully captured!</p>
            {showModelError model}
        </Card>
    """
    |> toReact
