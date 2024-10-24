module Samples.Components.ClickAwayListener.ClickAwayListener

open System

open Browser
open Fable.Core.JsInterop
open Feliz
open Feliz.MaterialUI

[<ReactComponent>]
let ClickAwayListener (key: string) =
  let anchor, setAnchor = React.useState<Types.HTMLElement option> None

  let isOpen = anchor.IsSome
  let id = if isOpen then "popper-test" else null

  let handleClickAway ev =
    setAnchor None

  Html.div [
    Mui.button [
      prop.onClick (fun ev ->
        let elem : Types.HTMLElement = unbox ev.currentTarget
        if isOpen then
          setAnchor None
        else
          setAnchor (Some elem)
      )
      button.variant.contained
      button.children "Popper test"
    ]

    Mui.popper [
      prop.id id
      popper.open' isOpen
      popper.anchorEl anchor
      popper.transition true
      popper.children (fun props ->
        Mui.grow [
          yield! props.TransitionProps.felizProps
          grow.children (
            Mui.paper [
              paper.children (
                Mui.clickAwayListener [
                  clickAwayListener.onClickAway handleClickAway
                  clickAwayListener.children (
                    Mui.typography [
                      typography.sx [
                        style.custom("p", 1)
                      ]
                      typography.children "This a popper test"
                    ]
                  )
                ]
              )
            ]
          )
        ]
      )
    ]
  ]
