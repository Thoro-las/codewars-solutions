import std/strformat
import math

proc iterPi*(epsilon: float64): string =
  var approx: float64 = 0
  var index: int = 0
  while abs(approx - PI) >= epsilon:
    approx = approx + 4*(-1)^index / (2*index + 1)
    index = index + 1

  return &"[{index}, {approx.round(10)}]"

echo $(iterPi 0.0000001)
