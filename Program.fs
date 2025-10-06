let i = 10
let f = 10.0            // type inference
let i2: int = 10        // explicit type
type Count = int        // type alias

let i3: Count = 10
printfn $"{i3}"         // print via strong interpolation
System.Console.WriteLine(i3)
let add a b = a + b     // function definition
assert(add 3 7 = 10)    // built-in assert; parens specify precedence, not function

let addFive = add 5     // aytomatic curring
assert(addFive 10 = 15) // notice equality check with single equals

let addPair(a,b) = a + b // comma makes a tuple; parens make it happen before function
assert(addPair(5,2) = 7)
let pair = 4, 5
assert(addPair pair = 9)

if true then 1 else 0   // conditional expression (=> 1)
let factorial n =   // default params not allowed; can use nested function instead
    let rec f n product = // rec keyword for recursion (F# has tail call optimization)
        if n < 1 then product else
            f(n-1) (product*n)
    f n 1
assert(factorial 5 = 120)

let addFromLambda = fun a b -> a + b // anonymous function
assert(addFromLambda 3 10 = 13)     // use it like normal
assert((((addFromLambda) 3) 10) = 13) // auto curries like normal

// SICP-style lists from functions
let rec nil name:obj =
    if name = "nil?" then true else
        nil

let cons a b name:obj =
    if name = "car" then a else
        if name = "cdr" then b else
            if name = "nil?" then false else
                nil

type SList = string -> obj
let isNil (lst: SList) = lst "nil?" :?> bool //:?> is how you cast
let car (lst: SList) : obj = lst "car"
let cdr (lst : SList) = lst "cdr" :?> SList