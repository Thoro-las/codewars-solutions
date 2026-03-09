let createPhoneNumber (numbers: int list) : string =
  let parts =
    [ 0, 2; 3, 5; 6, 10 ]
    |> List.map (fun (i, j) ->
      numbers[i..j] |> List.map string |> String.concat "")

  sprintf "(%s) %s-%s" parts[0] parts[1] parts[2]

printfn "%A" (createPhoneNumber [ 0; 1; 2; 3; 4; 5; 6; 7; 8; 9 ])
