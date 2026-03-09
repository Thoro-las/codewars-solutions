let firstNonRepeatingLetter (text: string) = // : string =
  text
  |> Seq.map (fun c -> c, c)
  |> Seq.countBy (fun s -> (fst s |> string).ToLower())
  |> Seq.distinct
  |> Seq.tryFind (fun (_, j) -> j = 1)
  |> (Option.defaultValue ("", 1) >> fst)

printfn "%A" (firstNonRepeatingLetter "lello World")
printfn "%A" (firstNonRepeatingLetter "Lll")
printfn "%A" (firstNonRepeatingLetter "LeleE")
