namespace Feliz.MaterialUI.X

(*////////////////////////////////
/// THIS FILE IS AUTO-GENERATED //
////////////////////////////////*)

open System.ComponentModel
open Fable.Core
open Fable.Core.JsInterop
open Feliz
open Feliz.MaterialUI

[<AutoOpen; EditorBrowsable(EditorBrowsableState.Never)>]
module MuiXHelpers =

  open Fable.React

  let reactElement (el: ReactElementType) (props: 'a) : ReactElement =
    import "createElement" "react"

  let reactElementTag (tag: string) (props: 'a) : ReactElement =
    import "createElement" "react"

  let createElement (el: ReactElementType) (properties: IReactProperty seq) : ReactElement =
    reactElement el (!!properties |> Object.fromFlatEntries)

  let createElementTag (tag: string) (properties: IReactProperty seq) : ReactElement =
    reactElementTag tag (!!properties |> Object.fromFlatEntries)

[<Erase>]
type MuiX =

  static member inline dateCalendar props = createElement (import "DateCalendar" "@mui/x-date-pickers-pro/DateCalendar") props

  static member inline dateField props = createElement (import "DateField" "@mui/x-date-pickers-pro/DateField") props

  static member inline datePicker props = createElement (import "DatePicker" "@mui/x-date-pickers-pro/DatePicker") props

  static member inline datePickerToolbar props = createElement (import "DatePickerToolbar" "@mui/x-date-pickers-pro") props

  static member inline dateRangeCalendar props = createElement (import "DateRangeCalendar" "@mui/x-date-pickers-pro/DateRangeCalendar") props

  static member inline dateRangePicker props = createElement (import "DateRangePicker" "@mui/x-date-pickers-pro/DateRangePicker") props

  static member inline dateRangePickerDay props = createElement (import "DateRangePickerDay" "@mui/x-date-pickers-pro/DateRangePickerDay") props

  static member inline dateRangePickerToolbar props = createElement (import "DateRangePickerToolbar" "@mui/x-date-pickers-pro") props

  static member inline dateTimeField props = createElement (import "DateTimeField" "@mui/x-date-pickers-pro/DateTimeField") props

  static member inline dateTimePicker props = createElement (import "DateTimePicker" "@mui/x-date-pickers-pro/DateTimePicker") props

  static member inline dateTimePickerTabs props = createElement (import "DateTimePickerTabs" "@mui/x-date-pickers-pro") props

  static member inline dateTimePickerToolbar props = createElement (import "DateTimePickerToolbar" "@mui/x-date-pickers-pro") props

  static member inline dayCalendarSkeleton props = createElement (import "DayCalendarSkeleton" "@mui/x-date-pickers-pro/DayCalendarSkeleton") props

  static member inline desktopDatePicker props = createElement (import "DesktopDatePicker" "@mui/x-date-pickers-pro/DesktopDatePicker") props

  static member inline desktopDateRangePicker props = createElement (import "DesktopDateRangePicker" "@mui/x-date-pickers-pro/DesktopDateRangePicker") props

  static member inline desktopDateTimePicker props = createElement (import "DesktopDateTimePicker" "@mui/x-date-pickers-pro/DesktopDateTimePicker") props

  static member inline desktopTimePicker props = createElement (import "DesktopTimePicker" "@mui/x-date-pickers-pro/DesktopTimePicker") props

  static member inline digitalClock props = createElement (import "DigitalClock" "@mui/x-date-pickers-pro/DigitalClock") props

  static member inline localizationProvider props = createElement (import "LocalizationProvider" "@mui/x-date-pickers-pro/LocalizationProvider") props

  static member inline mobileDatePicker props = createElement (import "MobileDatePicker" "@mui/x-date-pickers-pro/MobileDatePicker") props

  static member inline mobileDateRangePicker props = createElement (import "MobileDateRangePicker" "@mui/x-date-pickers-pro/MobileDateRangePicker") props

  static member inline mobileDateTimePicker props = createElement (import "MobileDateTimePicker" "@mui/x-date-pickers-pro/MobileDateTimePicker") props

  static member inline mobileTimePicker props = createElement (import "MobileTimePicker" "@mui/x-date-pickers-pro/MobileTimePicker") props

  static member inline monthCalendar props = createElement (import "MonthCalendar" "@mui/x-date-pickers-pro/MonthCalendar") props

  static member inline multiInputDateRangeField props = createElement (import "MultiInputDateRangeField" "@mui/x-date-pickers-pro/MultiInputDateRangeField") props

  static member inline multiInputDateTimeRangeField props = createElement (import "MultiInputDateTimeRangeField" "@mui/x-date-pickers-pro/MultiInputDateTimeRangeField") props

  static member inline multiInputTimeRangeField props = createElement (import "MultiInputTimeRangeField" "@mui/x-date-pickers-pro/MultiInputTimeRangeField") props

  static member inline multiSectionDigitalClock props = createElement (import "MultiSectionDigitalClock" "@mui/x-date-pickers-pro/MultiSectionDigitalClock") props

  static member inline pickersActionBar props = createElement (import "PickersActionBar" "@mui/x-date-pickers-pro/PickersActionBar") props

  static member inline pickersDay props = createElement (import "PickersDay" "@mui/x-date-pickers-pro/PickersDay") props

  static member inline pickersLayout props = createElement (import "PickersLayout" "@mui/x-date-pickers-pro/PickersLayout") props

  static member inline pickersShortcuts props = createElement (import "PickersShortcuts" "@mui/x-date-pickers-pro/PickersShortcuts") props

  static member inline singleInputDateRangeField props = createElement (import "SingleInputDateRangeField" "@mui/x-date-pickers-pro/SingleInputDateRangeField") props

  static member inline singleInputDateTimeRangeField props = createElement (import "SingleInputDateTimeRangeField" "@mui/x-date-pickers-pro/SingleInputDateTimeRangeField") props

  static member inline singleInputTimeRangeField props = createElement (import "SingleInputTimeRangeField" "@mui/x-date-pickers-pro/SingleInputTimeRangeField") props

  static member inline staticDatePicker props = createElement (import "StaticDatePicker" "@mui/x-date-pickers-pro/StaticDatePicker") props

  static member inline staticDateRangePicker props = createElement (import "StaticDateRangePicker" "@mui/x-date-pickers-pro/StaticDateRangePicker") props

  static member inline staticDateTimePicker props = createElement (import "StaticDateTimePicker" "@mui/x-date-pickers-pro/StaticDateTimePicker") props

  static member inline staticTimePicker props = createElement (import "StaticTimePicker" "@mui/x-date-pickers-pro/StaticTimePicker") props

  static member inline timeClock props = createElement (import "TimeClock" "@mui/x-date-pickers-pro/TimeClock") props

  static member inline timeField props = createElement (import "TimeField" "@mui/x-date-pickers-pro/TimeField") props

  static member inline timePicker props = createElement (import "TimePicker" "@mui/x-date-pickers-pro/TimePicker") props

  static member inline timePickerToolbar props = createElement (import "TimePickerToolbar" "@mui/x-date-pickers-pro") props

  static member inline yearCalendar props = createElement (import "YearCalendar" "@mui/x-date-pickers-pro/YearCalendar") props
