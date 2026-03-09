let duplicateCount (text: string) : int=
  text.ToLower()
  |> Seq.countBy (fun c -> c)
  |> Seq.filter (fun (_, y) -> y > 1)
  |> Seq.length

printfn "%A" (duplicateCount "Hello World")
