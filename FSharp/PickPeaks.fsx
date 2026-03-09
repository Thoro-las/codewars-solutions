type PeakPositionInfo = { Pos: int list; Peaks: int list }

let pickPeaks (items: int list) : PeakPositionInfo =
  let n = List.length items

  let results =
    List.zip3 items[0 .. n - 3] items[1 .. n - 2] items[2 .. n - 1]
    |> List.zip [ 1 .. n - 2 ]
    |> List.filter (fun (_, (a, b, c)) -> a < b && b >= c)
    |> List.map (fun (x, (_, v, _)) -> x, v)
    |> List.unzip

  { Pos = fst results
    Peaks = snd results }


printfn "%A" (pickPeaks [ 1; 2; 3; 2; 1; 5; 3; 2 ])
printfn "%A" (pickPeaks [ 1; 2; 3; 3; 3; 1; 3; 2 ])
