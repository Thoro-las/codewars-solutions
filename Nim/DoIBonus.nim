import std/strformat

proc bonusTime*(salary: int, bonus: bool): string =
  return &"\u00A3{salary * (if bonus: 10 else: 1)}"

echo &"{bonusTime(3, true)}"
echo &"{bonusTime(2, false)}"
