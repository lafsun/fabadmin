module MyIP

open Elmish
open Fable.Core
open Fable.Core.JsInterop

// API Response Model
type NetworkInfo = {
    ip: string
    region: string
    isp: string
    asn: string
    latitude: float
    longitude: float
}

// Module State
type Model = {
    NetworkInfo: NetworkInfo option
    IsLoading: bool
    Error: string option
}

// Messages
type Msg =
    | FetchIP
    | FetchSuccess of NetworkInfo
    | FetchError of exn

// API Call
let fetchMyIP () : JS.Promise<NetworkInfo> =
    promise {
        let! response = Fetch.fetch "https://uapis.cn/api/v1/network/myip" []
        let! json = response.json<NetworkInfo>()
        return json
    }

// Init
let init () = 
    { NetworkInfo = None
      IsLoading = false
      Error = None }, 
    Cmd.none

// Update
let update msg model =
    match msg with
    | FetchIP ->
        { model with IsLoading = true; Error = None },
        Cmd.OfPromise.either fetchMyIP () FetchSuccess FetchError
    
    | FetchSuccess info ->
        { model with 
            NetworkInfo = Some info
            IsLoading = false
            Error = None }, 
        Cmd.none
    
    | FetchError error ->
        { model with 
            IsLoading = false
            Error = Some error.Message }, 
        Cmd.none

let inline showModelError(model: Model) =
    match model.Error with
    | Some error -> JSX.jsx $"""<Alert type="error" title="Error">{error}</Alert>"""
    | None -> null
// View
let view (model: Model) (dispatch: Msg -> unit) =
    let buttonText = if model.IsLoading then "Loading..." else "Fetch My IP"
    let alertType = if model.NetworkInfo.IsSome then "success" else "info"
    let alertMessage = 
        match model.NetworkInfo with
        | Some info -> $"IP: {info.ip} | Region: {info.region} | ISP: {info.isp}"
        | None -> "Click the button to fetch your IP information"
    
    JSX.jsx $"""
        import {{ Card, Button, Alert, Space }} from 'antd'
        import {{ GlobalOutlined, ReloadOutlined }} from '@ant-design/icons'
        
        <Card title="Network Information" style={{{{ maxWidth: '600px' }}}}>
            <Space orientation="vertical" size="large" style={{{{ width: '100%%' }}}}>
                <Button 
                    type="primary"
                    icon={if model.IsLoading then null else JSX.jsx("<ReloadOutlined />")}
                    onClick={fun _ -> dispatch Msg.FetchIP}
                    disabled={model.IsLoading}
                >
                    {buttonText}
                </Button>
                
                <Alert 
                    type={alertType}
                    title={alertMessage}
                />
                {showModelError model}
            </Space>
        </Card>
    """
    |> JSXHelpers.toReact
