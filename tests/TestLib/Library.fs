namespace TestLib

module ModelBased =
    open Lib.ModelBased
    open FsCheck.FSharp
    open FsCheck.Experimental

    let inline createSpec<'Counter, 'Testable when 'Counter :> ICounter>
        ([<InlineIfLambda>] assertEq: int -> int -> 'Testable)
        ([<InlineIfLambda>] ctor)
        =
        let inc =
            { new Operation<'Counter, int>() with
                member __.Run m = m + 1

                member __.Check(c, m) =
                    let res = c.Inc()
                    assertEq m res |> Prop.label (sprintf "Inc: model = %i, actual = %i" m res)

                override __.ToString() = "inc"
            }

        let dec =
            { new Operation<'Counter, int>() with
                member __.Run m = m - 1
                override __.Pre m = m > 0

                member __.Check(c, m) =
                    let res = c.Dec()
                    assertEq m res |> Prop.label (sprintf "Dec: model = %i, actual = %i" m res)

                override __.ToString() = "dec"
            }

        let reset =
            { new Operation<'Counter, int>() with
                member __.Run _ = 0

                member __.Check(c, m) =
                    c.Reset()
                    assertEq 0 m |> Prop.label (sprintf "Reset: model = %i, actual = %i" m 0)

                override __.ToString() = "reset"
            }

        let create initialValue =
            { new Setup<'Counter, int>() with
                member __.Actual() = ctor initialValue

                member __.Model() = initialValue
            }

        { new Machine<'Counter, int>() with
            member __.Setup = Gen.choose (0, 3) |> Gen.map create |> Arb.fromGen
            member __.Next _ = Gen.elements [ inc; dec; reset ]
        }
