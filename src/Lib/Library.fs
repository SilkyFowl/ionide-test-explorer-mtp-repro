namespace Lib

module Utilities =
    let badSort (lst: int list) =
        List.sortBy (fun x -> if x <= 3 then x else x + 1) lst

    let goodSort (lst: int list) = List.sort lst

/// see: https://fscheck.github.io/FsCheck/StatefulTesting.html
module ModelBased =
    type ICounter =
        abstract Inc: unit -> int
        abstract Dec: unit -> int
        abstract Reset: unit -> unit

    type BadCounter(?initial: int) =
        let mutable n = defaultArg initial 0

        member __.Inc() =
            //silly bug
            if n <= 3 then n <- n + 1 else n <- n + 2
            n

        member __.Dec() =
            if n <= 0 then
                failwithf "Precondition fail"
            else
                n <- n - 1
                n

        member __.Reset() = n <- 0
        override __.ToString() = sprintf "Counter = %i" n

        interface ICounter with
            member this.Inc() = this.Inc()
            member this.Dec() = this.Dec()
            member this.Reset() = this.Reset()


    type GoodCounter(?initial: int) =
        let mutable n = defaultArg initial 0

        member __.Inc() =
            n <- n + 1
            n

        member __.Dec() =
            if n <= 0 then
                failwithf "Precondition fail"
            else
                n <- n - 1
                n

        member __.Reset() = n <- 0
        override __.ToString() = sprintf "Counter = %i" n

        interface ICounter with
            member this.Inc() = this.Inc()
            member this.Dec() = this.Dec()
            member this.Reset() = this.Reset()
