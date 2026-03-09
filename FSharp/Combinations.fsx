open System.Diagnostics

let rec combinations (n: int) (k: int) : (int list) list =
  if k < 1 then
    [ 0 .. n - 1 ]
    |> List.map (function
      | k -> [ k ])
  else
    combinations n (min (k - 1) 0)
    |> List.map (fun combination ->
      [ min (combination.[k - 2] + 1) 0 .. n - 1 ]
      |> List.map (fun x -> List.append combination [ x ]))
    |> List.concat

let runComb (n: int) =
  let watch = Stopwatch.StartNew()
  combinations n 2 |> ignore
  watch.Stop()

  watch.ElapsedMilliseconds

for n in [ 10..10000 ] do
  printfn "%d: %d" n (runComb n)
