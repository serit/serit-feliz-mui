namespace Feliz.MaterialUI.X

(*////////////////////////////////
/// THIS FILE IS AUTO-GENERATED //
////////////////////////////////*)

open System.ComponentModel
open Fable.Core
open Feliz
open Feliz.MaterialUI

[<AutoOpen; EditorBrowsable(EditorBrowsableState.Never)>]
module classesProps =

  module dateRangePickerDay =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the root element if `isHighlighting=true`.
      static member inline rangeIntervalDayHighlight(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayHighlight", className)
      /// Styles applied to the root element if `isStartOfHighlighting=true`.
      static member inline rangeIntervalDayHighlightStart(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayHighlightStart", className)
      /// Styles applied to the root element if `isEndOfHighlighting=true`.
      static member inline rangeIntervalDayHighlightEnd(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayHighlightEnd", className)
      /// Styles applied to the preview element.
      static member inline rangeIntervalPreview(className: string) : IReactProperty = unbox ("classes.rangeIntervalPreview", className)
      /// Styles applied to the root element if `isPreviewing=true`.
      static member inline rangeIntervalDayPreview(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayPreview", className)
      /// Styles applied to the root element if `isStartOfPreviewing=true`.
      static member inline rangeIntervalDayPreviewStart(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayPreviewStart", className)
      /// Styles applied to the root element if `isEndOfPreviewing=true`.
      static member inline rangeIntervalDayPreviewEnd(className: string) : IReactProperty = unbox ("classes.rangeIntervalDayPreviewEnd", className)
      /// Styles applied to the root element if `outsideCurrentMonth=true`
      static member inline outsideCurrentMonth(className: string) : IReactProperty = unbox ("classes.outsideCurrentMonth", className)
      /// Styles applied to the root element if `day` is the start of the month.
      static member inline startOfMonth(className: string) : IReactProperty = unbox ("classes.startOfMonth", className)
      /// Styles applied to the root element if `day` is the end of the month.
      static member inline endOfMonth(className: string) : IReactProperty = unbox ("classes.endOfMonth", className)
      /// Styles applied to the root element if `day` is the first visible cell of the month.
      static member inline firstVisibleCell(className: string) : IReactProperty = unbox ("classes.firstVisibleCell", className)
      /// Styles applied to the root element if `day` is the last visible cell of the month.
      static member inline lastVisibleCell(className: string) : IReactProperty = unbox ("classes.lastVisibleCell", className)
      /// Styles applied to the root element if it is an empty cell used to fill the week.
      static member inline hiddenDayFiller(className: string) : IReactProperty = unbox ("classes.hiddenDayFiller", className)
      /// Styles applied to the day element.
      static member inline day(className: string) : IReactProperty = unbox ("classes.day", className)
      /// Styles applied to the day element if `isHighlighting=false`.
      static member inline dayOutsideRangeInterval(className: string) : IReactProperty = unbox ("classes.dayOutsideRangeInterval", className)
      /// Styles applied to the day element if `selected=false` and `isHighlighting=true`.
      static member inline dayInsideRangeInterval(className: string) : IReactProperty = unbox ("classes.dayInsideRangeInterval", className)
      /// Styles applied to the day element if `selected=false`.
      static member inline notSelectedDate(className: string) : IReactProperty = unbox ("classes.notSelectedDate", className)
  
  
  module dateTimePickerTabs =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
  
  
  module dateTimePickerToolbar =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the date container element.
      static member inline dateContainer(className: string) : IReactProperty = unbox ("classes.dateContainer", className)
      /// Styles applied to the time container element.
      static member inline timeContainer(className: string) : IReactProperty = unbox ("classes.timeContainer", className)
      /// Styles applied to the time (except am/pm) container element.
      static member inline timeDigitsContainer(className: string) : IReactProperty = unbox ("classes.timeDigitsContainer", className)
      /// Styles applied to the time container if rtl.
      static member inline timeLabelReverse(className: string) : IReactProperty = unbox ("classes.timeLabelReverse", className)
      /// Styles applied to the separator element.
      static member inline separator(className: string) : IReactProperty = unbox ("classes.separator", className)
      /// Styles applied to the am/pm section.
      static member inline ampmSelection(className: string) : IReactProperty = unbox ("classes.ampmSelection", className)
      /// Styles applied to am/pm section in landscape mode.
      static member inline ampmLandscape(className: string) : IReactProperty = unbox ("classes.ampmLandscape", className)
      /// Styles applied to am/pm labels.
      static member inline ampmLabel(className: string) : IReactProperty = unbox ("classes.ampmLabel", className)
  
  
  module dayCalendarSkeleton =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the week element.
      static member inline week(className: string) : IReactProperty = unbox ("classes.week", className)
      /// Styles applied to the day element.
      static member inline daySkeleton(className: string) : IReactProperty = unbox ("classes.daySkeleton", className)
  
  
  module digitalClock =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the list (by default: MenuList) element.
      static member inline list(className: string) : IReactProperty = unbox ("classes.list", className)
      /// Styles applied to the list item (by default: MenuItem) element.
      static member inline item(className: string) : IReactProperty = unbox ("classes.item", className)
  
  
  module monthCalendar =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
  
  
  module multiSectionDigitalClock =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
  
  
  module pickersDay =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the root element if `disableMargin=false`.
      static member inline dayWithMargin(className: string) : IReactProperty = unbox ("classes.dayWithMargin", className)
      /// Styles applied to the root element if `outsideCurrentMonth=true` and `showDaysOutsideCurrentMonth=true`.
      static member inline dayOutsideMonth(className: string) : IReactProperty = unbox ("classes.dayOutsideMonth", className)
      /// Styles applied to the root element if `outsideCurrentMonth=true` and `showDaysOutsideCurrentMonth=false`.
      static member inline hiddenDaySpacingFiller(className: string) : IReactProperty = unbox ("classes.hiddenDaySpacingFiller", className)
      /// Styles applied to the root element if `disableHighlightToday=false` and `today=true`.
      static member inline today(className: string) : IReactProperty = unbox ("classes.today", className)
      /// State class applied to the root element if `selected=true`.
      static member inline selected(className: string) : IReactProperty = unbox ("classes.selected", className)
      /// State class applied to the root element if `disabled=true`.
      static member inline disabled(className: string) : IReactProperty = unbox ("classes.disabled", className)
  
  
  module timeClock =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
      /// Styles applied to the arrowSwitcher element.
      static member inline arrowSwitcher(className: string) : IReactProperty = unbox ("classes.arrowSwitcher", className)
  
  
  module yearCalendar =
  
    /// Override or extend the styles applied to the component.
    [<Erase>]
    type classes =
      /// Styles applied to the root element.
      static member inline root(className: string) : IReactProperty = unbox ("classes.root", className)
  
  