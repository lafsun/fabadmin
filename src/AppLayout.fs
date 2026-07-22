module AppLayout

open Elmish
open Elmish.Navigation
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers
open Routes

// Model
type Model = { Collapsed: bool }

// Messages
type Msg =
    | ToggleCollapse
    | NavigateTo of Routes.Route

// Init
let init () = 
    { Collapsed = false }, Cmd.none

// Update
let update msg model =
    match msg with
    | ToggleCollapse -> { model with Collapsed = not model.Collapsed }, Cmd.none
    | NavigateTo route -> 
        model, Navigation.newUrl (parseRoute route)

// View - Layout with Header, Sider (Menu), and Content
let view (model: Model) (dispatch: Msg -> unit) (currentRoute: Routes.Route) (content: JSX.Element) =
    JSX.jsx $"""
        import {{ Layout, Menu, Dropdown, Avatar, Space }} from 'antd'
        import {{ HomeOutlined, PieChartOutlined, UserOutlined, SearchOutlined, LogoutOutlined, GlobalOutlined, ClockCircleOutlined, PictureOutlined, BarChartOutlined, ThunderboltOutlined }} from '@ant-design/icons'
        
        <Layout style={{{{ height: '100vh', overflow: 'hidden' }}}}>
            <Layout.Header style={{{{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', background: '#001529', padding: '0 24px', flex: '0 0 auto' }}}}>
                <div style={{{{ color: 'white', fontSize: '20px', fontWeight: 'bold' }}}}>
                    Fable App
                </div>
                <Dropdown menu={createObj [
                    "items" ==> [|
                        createObj [
                            "key" ==> "logout"
                            "icon" ==> JSX.jsx $"<LogoutOutlined />"
                            "label" ==> "Logout"
                            "danger" ==> true
                        ]
                    |]
                    "onClick" ==> (fun e -> 
                        if e?key = "logout" then JS.console.log("User clicked logout"))
                ]} placement="bottomRight">
                    <Space style={{{{ cursor: 'pointer'}}}}>
                        <Avatar icon={JSX.jsx $"<UserOutlined />"} style={{{{ backgroundColor: '#1890ff' }}}}>
                        </Avatar>
                        <span style={{{{ color: 'white' }}}}>Alice</span>
                    </Space>
                </Dropdown>
            </Layout.Header>
            <Layout style={{{{ flex: 1, overflow: 'hidden' }}}}>
                <Layout.Sider 
                    collapsible
                    collapsed={model.Collapsed}
                    onCollapse={fun _ -> dispatch ToggleCollapse}
                    style={{{{ background: '#001529', overflow: 'auto', height: '100%%' }}}}
                >
                    <Menu
                        theme="dark"
                        mode="inline"
                        selectedKeys={[|
                            match currentRoute with
                            | Routes.Route.Home -> "home"
                            | Routes.Route.Counter -> "counter"
                            | Routes.Route.User _ -> "user"
                            | Routes.Route.Search _ -> "search"
                            | Routes.Route.Timer -> "timer"
                            | Routes.Route.MyIP -> "myip"
                            | Routes.Route.PixiDemo -> "pixi"
                            | Routes.Route.EChartsDemo -> "echarts"
                            | Routes.Route.BabylonDemo -> "babylon"

                        |]}
                        onClick={fun e -> 
                            let key = e?key
                            let route =
                                match key with
                                | "home" -> Routes.Route.Home
                                | "counter" -> Routes.Route.Counter
                                | "user" -> Routes.Route.User ""
                                | "search" -> Routes.Route.Search("react", Some "18")
                                | "timer" -> Routes.Route.Timer
                                | "myip" -> Routes.Route.MyIP
                                | "pixi" -> Routes.Route.PixiDemo
                                | "echarts" -> Routes.Route.EChartsDemo
                                | "babylon" -> Routes.Route.BabylonDemo
                                | _ -> Routes.Route.Home
                            
                            dispatch (NavigateTo route)
                        }
                        items={[|
                            {| key = "home"; icon = JSX.jsx $"<HomeOutlined />"; label = "Home" |}
                            {| key = "counter"; icon = JSX.jsx $"<PieChartOutlined />"; label = "Counter" |}
                            {| key = "timer"; icon = JSX.jsx $"<ClockCircleOutlined />"; label = "Timer" |}
                            {| key = "myip"; icon = JSX.jsx $"<GlobalOutlined />"; label = "My IP" |}
                            {| key = "pixi"; icon = JSX.jsx $"<PictureOutlined />"; label = "PixiJS" |}
                            {| key = "echarts"; icon = JSX.jsx $"<BarChartOutlined />"; label = "ECharts" |}
                            {| key = "babylon"; icon = JSX.jsx $"<ThunderboltOutlined />"; label = "BabylonJS" |}
                            {| key = "user"; icon = JSX.jsx $"<UserOutlined />"; label = "User" |}
                            {| key = "search"; icon = JSX.jsx $"<SearchOutlined />"; label = "Search" |}
                        |]}
                    />
                </Layout.Sider>
                <Layout.Content
                    style={{{{
                        padding: '24px',
                        margin: 0,
                        overflow: 'auto',
                        background: '#f0f2f5',
                        height: '100%%'
                    }}}}
                >
                    {content}
                </Layout.Content>
            </Layout>
        </Layout>
    """
    |> toReact
