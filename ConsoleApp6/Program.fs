open System

let amountline() =
    int(Console.ReadLine())

let askK() =
    printf "Введите элемент: "
    Console.ReadLine()

let readline(index: int) =
    printf "Введите последовательность %d: " index
    Console.ReadLine()

let addline(count: int) =
    seq { for i in 1 .. count -> readline i }

let add (k: string) (s: string) =
    s + k

let uni k strings =
    Seq.map (add k) strings

let print before after =
    printfn "\n Новая последовательность:"
    Seq.iteri (fun i s -> printfn "  %d- \"%s\"" (i + 1) s) after

[<EntryPoint>]
let main argv =
    (*
    printf "Введите кол-во последовательностей: "
    let count = amountline()
    let k = askK()
    printfn "\n Введите %d последовательности:" count
    let seq = addline count
    let seq2 = uni k seq
    print seq seq2
    *)
    printf "Введите кол-во последовательностей: "
    let count = amountline()
    printfn "\nВведите %d последовательности:" count
    let strings = addline count
    let first = Seq.head strings
    let shortest = 
        Seq.fold (fun acc s -> 
            if String.length s < String.length acc then s else acc) 
            first strings

    printfn "\nСамая короткая последовательность: \"%s\"" shortest 
    0

    0