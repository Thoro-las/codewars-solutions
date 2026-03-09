let solve (n: int) : int =
  if n >= 0
    then [ 1..n ] |> List.filter (fun x -> (x % 3) * (x % 5) = 0) |> List.sum
    else 0
