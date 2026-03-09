let disemvowel (s: string) : string =
  s |> String.filter (fun x -> List.contains x [ 'a'; 'e'; 'u'; 'o'; 'i'; 'A'; 'E'; 'U'; 'O'; 'I'] |> not)

printfn "%A" (disemvowel "This website is for losers LOL!")
