ClickAwayListener
===

Here will show all you need to know about the ClickAwayListener. The example
under is a custom popper with a transition.

Note that you could use a `popover` Mui component instead, but it uses a modal
internally. This has the unfortunate side-effect of overlaying the screen. As
in, you must press somewhere on the screen for it to disappear before being
allowed to press anything else. It also does not align/anchor in the best way.
Or, it wasn't obvious how you would center your popup easily.

Note when using transitions! Important that clickAwayListener is not a direct
child under the transition element. The ClickAwayListener does not expose a
forward ref, and will therefore not work. Use a `box` or `paper` that wraps your
`ClickAwayListener`.

```sample
ClickAwayListener.fs
```
