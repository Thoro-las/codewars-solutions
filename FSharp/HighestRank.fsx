let highestRank (values: int array) =
  values
  |> Array.countBy (fun value -> value)
  |> Array.sortByDescending (fun (value, count) -> count, value)
  |> Array.head |> fst

printfn "%A" (highestRank [|3; 2; 1; 3; 6; 6|])
