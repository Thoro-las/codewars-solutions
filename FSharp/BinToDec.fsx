let binToDec (s: string) =
  s
  |> Seq.mapi (fun i c ->
    if c = '1' then pown 2 (String.length s - i - 1) else 0)
  |> Seq.sum

[ for x in [ 0..1 ] do
    for y in [ 0..1 ] do
      for z in [ 0..1 ] do
        x, y, z ]
|> Seq.map (fun (x, y, z) -> sprintf "%d%d%d" x y z)
|> Seq.map (binToDec >> string)
|> String.concat "\n"
|> printfn "%s"
