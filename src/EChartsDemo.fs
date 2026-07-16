module EChartsDemo

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open JSXHelpers

// echarts-for-react default export (ReactECharts component)
[<ImportDefault("echarts-for-react")>]
let ReactECharts: obj = jsNative

// Chart types
type ChartType =
    | Line
    | Bar
    | Pie

// Model
type Model = {
    ChartType: ChartType
}

// Messages
type Msg =
    | ChangeChartType of ChartType

// Init
let init () =
    { ChartType = Line }, Cmd.none

// Update
let update msg model =
    match msg with
    | ChangeChartType chartType ->
        { model with ChartType = chartType }, Cmd.none

// Generate chart options based on type
let private getChartOption (chartType: ChartType) =
    match chartType with
    | Line ->
        let lineData = JS.Constructors.Array.from [|150; 230; 224; 218; 135; 147; 260|]
        createObj [
            "title" ==> createObj [ "text" ==> "Line Chart"; "left" ==> "center" ]
            "tooltip" ==> createObj [ "trigger" ==> "axis" ]
            "xAxis" ==> createObj [
                "type" ==> "category"
                "data" ==> [| "Mon"; "Tue"; "Wed"; "Thu"; "Fri"; "Sat"; "Sun" |]
            ]
            "yAxis" ==> createObj [ "type" ==> "value" ]
            "series" ==> [|
                createObj [
                    "name" ==> "Sales"
                    "type" ==> "line"
                    "data" ==> lineData
                    "smooth" ==> true
                    "lineStyle" ==> createObj [ "width" ==> 3 ]
                    "symbolSize" ==> 8
                ]
            |]
        ]
    | Bar ->
        let barData = JS.Constructors.Array.from [45; 78; 32; 56; 41]
        let borderRadius = JS.Constructors.Array.from [6; 6; 0; 0]
        createObj [
            "title" ==> createObj [ "text" ==> "Bar Chart"; "left" ==> "center" ]
            "tooltip" ==> createObj [ "trigger" ==> "axis" ]
            "xAxis" ==> createObj [
                "type" ==> "category"
                "data" ==> [| "Apple"; "Banana"; "Orange"; "Grape"; "Peach" |]
            ]
            "yAxis" ==> createObj [ "type" ==> "value" ]
            "series" ==> [|
                createObj [
                    "name" ==> "Fruits"
                    "type" ==> "bar"
                    "data" ==> barData
                    "itemStyle" ==> createObj [
                        "borderRadius" ==> borderRadius
                    ]
                ]
            |]
        ]
    | Pie ->
        createObj [
            "title" ==> createObj [ "text" ==> "Pie Chart"; "left" ==> "center" ]
            "tooltip" ==> createObj [ "trigger" ==> "item" ]
            "series" ==> [|
                createObj [
                    "name" ==> "Access From"
                    "type" ==> "pie"
                    "radius" ==> "50%"
                    "center" ==> [| "50%"; "55%" |]
                    "data" ==> [|
                        createObj [ "value" ==> 1048; "name" ==> "Search Engine" ]
                        createObj [ "value" ==> 735; "name" ==> "Direct" ]
                        createObj [ "value" ==> 580; "name" ==> "Email" ]
                        createObj [ "value" ==> 484; "name" ==> "Union Ads" ]
                        createObj [ "value" ==> 300; "name" ==> "Video Ads" ]
                    |]
                    "emphasis" ==> createObj [
                        "itemStyle" ==> createObj [
                            "shadowBlur" ==> 10
                            "shadowOffsetX" ==> 0
                            "shadowColor" ==> "rgba(0, 0, 0, 0.5)"
                        ]
                    ]
                ]
            |]
        ]

// View
let view (model: Model) (dispatch: Msg -> unit) =
    let option = getChartOption model.ChartType
    let currentType = model.ChartType
    let typeStr =
        match currentType with
        | Line -> "Line"
        | Bar -> "Bar"
        | Pie -> "Pie"

    JSX.jsx $"""
        import {{ Card, Radio, Space, Typography }} from 'antd'
        import ReactECharts from 'echarts-for-react'

        <Card title="ECharts Demo" style={{{{ width: '100%%' }}}}>
            <Space orientation="vertical" style={{{{ width: '100%%' }}}}>
                <Typography.Text type="secondary">
                    Switch between chart types to see ECharts in action
                </Typography.Text>
                <Radio.Group
                    value={typeStr}
                    onChange={fun e ->
                        match e?target?value with
                        | "Line" -> dispatch (ChangeChartType Line)
                        | "Bar"  -> dispatch (ChangeChartType Bar)
                        | "Pie"  -> dispatch (ChangeChartType Pie)
                        | _ -> ()
                    }
                    buttonStyle="solid"
                    size="middle"
                >
                    <Radio.Button value="Line">Line</Radio.Button>
                    <Radio.Button value="Bar">Bar</Radio.Button>
                    <Radio.Button value="Pie">Pie</Radio.Button>
                </Radio.Group>
                <ReactECharts option={option} notMerge={true} style={{{{ height: '420px' }}}} />
            </Space>
        </Card>
    """
    |> toReact
