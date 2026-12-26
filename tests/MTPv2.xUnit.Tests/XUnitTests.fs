module XUnitTests

open Xunit

[<Fact(DisplayName = "Failure without expected/actual values")>]
let HasDisplayName () =
    Assert.Fail "A diagnostic failure without expected/actual values."

let private failFromHelper () =
    Assert.Fail "A diagnostic failure from a helper method."

[<Fact>]
let ``failure includes a helper stack frame`` () = failFromHelper ()

[<Fact>]
let ``failure with diff view`` () = Assert.Equal(1, 2)

module PropertyTests =
    open Lib
    open FsCheck.FSharp
    open FsCheck.Xunit

    let (.=.) left right =
        left = right |> Prop.label (sprintf "%A = %A" left right)

    [<Property>]
    let ``goodSort matches the standard sort with raw view`` (values: int list) =
        List.sort values .=. Utilities.goodSort values

    [<Property>]
    let ``goodSort matches the standard sort with diff view`` (values: int list) =
        Assert.Equal<int>(List.sort values, Utilities.goodSort values)

    [<Property>]
    let ``badSort matches the standard sort at integer boundaries with raw view`` (values: int list) =
        let input = System.Int32.MaxValue :: -1 :: values

        List.sort input .=. Utilities.badSort input

    [<Property>]
    let ``badSort matches the standard sort at integer boundaries with diff view`` (values: int list) =
        let input = System.Int32.MaxValue :: -1 :: values
        Assert.Equal<int>(List.sort input, Utilities.badSort input)


module ModelBasedTests =
    open Lib.ModelBased
    open TestLib.ModelBased
    open FsCheck.Xunit
    open FsCheck.Experimental

    let inline specWithRawView ([<InlineIfLambda>] ctor) = createSpec (fun m r -> m = r) ctor

    [<Property>]
    let ``BadCounter with raw view`` () =
        let machine = specWithRawView (fun initialValue -> new BadCounter(initialValue))
        StateMachine.toProperty machine

    [<Property>]
    let ``GoodCounter with raw view`` () =
        let machine = specWithRawView (fun initialValue -> new GoodCounter(initialValue))
        StateMachine.toProperty machine

    let inline specWithDiffView ([<InlineIfLambda>] ctor) =
        createSpec (fun m r -> Assert.Equal(m, r)) ctor

    [<Property>]
    let ``BadCounter with diff view`` () =
        let machine = specWithDiffView (fun initialValue -> new BadCounter(initialValue))
        StateMachine.toProperty machine

    [<Property>]
    let ``GoodCounter with diff view`` () =
        let machine = specWithDiffView (fun initialValue -> new GoodCounter(initialValue))
        StateMachine.toProperty machine
