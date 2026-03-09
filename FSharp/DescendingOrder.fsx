let descendingOrder (n: int) : int =
  n
  |> List.unfold (function
    | n when n <= 0 -> None
    | n -> Some(n % 10, n / 10))
  |> List.rev
  |> List.sortDescending
  |> List.fold (fun n c -> n*10 + c) 0

printfn "%A" (descendingOrder 512421)
