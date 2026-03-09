open System.Text
open System.Security.Cryptography

let md5 (input: string) : string =
  input
  |> Encoding.UTF8.GetBytes
  |> MD5.Create().ComputeHash
  |> Array.map (sprintf "%02x")
  |> String.concat ""

let crack (hash: string) =
  let vals: int list = [ 0..9 ]

  [ for i in vals do
      for j in vals do
        for k in vals do
          for l in vals do
            for m in vals do
              i, j, k, l, m ]
  |> List.map (fun (i, j, k, l, m) -> sprintf "%d%d%d%d%d" i j k l m)
  |> List.map (fun m -> m, md5 m)
  |> List.tryFind (snd >> (=) hash)
  |> Option.map fst
  |> Option.defaultValue ""


printfn "%A" (crack (md5 "00078"))
printfn "%A" (crack "827ccb0eea8a706c4c34a16891f84e7b")
